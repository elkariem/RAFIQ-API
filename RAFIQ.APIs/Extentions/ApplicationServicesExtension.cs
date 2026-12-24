using Asp.Versioning;
using Azure.Identity;
using Azure.Storage.Blobs;
using FFMpegCore;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RAFIQ.APIs.Errors;
using RAFIQ.Application.Configurations;
using RAFIQ.Application.FluentValidation;
using RAFIQ.Application.Helpers;
using RAFIQ.Application.Persistence;
using RAFIQ.Application.Services.Core;
using RAFIQ.Application.Services.Identity;
using RAFIQ.Application.Services.Payment;
using RAFIQ.Infrastructure.Identity;
using RAFIQ.Infrastructure.Payment;
using RAFIQ.Infrastructure.Payment.Data;
using RAFIQ.Infrastructure.Persistence;
using RAFIQ.Infrastructure.Persistence.Data;
using RAFIQ.Infrastructure.Services.Core;
using StackExchange.Redis;
using System.Net.Http.Headers;

namespace RAFIQ.APIs.Extentions
{
    public static class ApplicationServicesExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<RafiqContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddSingleton<IConnectionMultiplexer>(options =>
            {
                var connection = configuration.GetConnectionString("Redis");
                return ConnectionMultiplexer.Connect(connection);
            });

            services.AddScoped<IWishlistRepository, WishlistRepository>();

            services.AddScoped<IWishlistService, WishlistService>();

            services.AddScoped<IProfileService, ProfileService>();

            services.AddScoped<IDashboardService, DashboardService>();

            services.AddScoped<IJobRoleService, JobRoleService>();

            services.AddScoped<IInstructorApplicationService, InstructorApplicationService>();

            services.AddScoped<ICourseCategoryService, CourseCategoryService>();

            services.AddScoped<IBatchService, BatchService>();

            services.AddScoped<IOnlineCourseService, OnlineCourseService>();

            services.AddScoped<IUnitOfWork, RafiqContextUnitOfWork>();

            services.AddTransient<OnlineCourseThumbnailUrlResolver>();

            services.AddTransient<BatchThumbnailUrlResolver>();

            services.AddTransient<ProfilePictureUrlResolver>();

            services.Configure<ThumbnailOptions>(configuration.GetSection("ThumbnailOptions"));

            services.Configure<ProfilePictureOptions>(configuration.GetSection("ProfilePictureOptions"));

            // Regiter AutoMapper
            services.AddAutoMapper(cfg => { }, typeof(MappingProfiles).Assembly);

            // Regiter Validators
            services.AddValidatorsFromAssembly(typeof(ResumeValidator).Assembly);

            // Register FFmpeg
            GlobalFFOptions.Configure(new FFOptions
            {
                BinaryFolder = configuration["FFmpeg:BinaryFolder"]
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(
                            "https://rafiq-frontend-gilt.vercel.app",
                            "http://localhost:5173",
                            "http://127.0.0.1:5173")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Register Api Versioning
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);

                options.AssumeDefaultVersionWhenUnspecified = true;

                options.ReportApiVersions = true;

                options.ApiVersionReader = new UrlSegmentApiVersionReader();

            }).AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";

                options.SubstituteApiVersionInUrl = true;
            });

            // Configure API Validation Error Response
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(model => model.Value.Errors.Any())
                                            .SelectMany(model => model.Value.Errors)
                                            .Select(E => E.ErrorMessage)
                                            .ToList();

                    var ValidationErrorResponse = new ApiValidationResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(ValidationErrorResponse);
                };
            });

            return services;
        }
    }
}
