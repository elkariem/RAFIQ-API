using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using RAFIQ.APIs.Extentions;
using RAFIQ.APIs.Middlewares;
using RAFIQ.Infrastructure.Identity;
using RAFIQ.Infrastructure.Identity.Data.DataSeed;
using RAFIQ.Infrastructure.Persistence.Data;
using RAFIQ.Infrastructure.Persistence.Data.DataSeed;
using System.Text.Json.Serialization;

namespace RAFIQ.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region configuration
            builder.Services.AddControllers()
                 .AddJsonOptions(options =>
                 {
                     options.JsonSerializerOptions.Converters.Add(
                         new JsonStringEnumConverter()
                     );
                 });
            
            builder.Services.AddSwaggerServices();

            builder.Services.AddApplicationServices(builder.Configuration);
            
            builder.Services.AddStorageServices(builder.Configuration);
            
            builder.Services.AddIdentityServices(builder.Configuration);

            builder.Services.AddPaymentServices(builder.Configuration);
            
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                options.ForwardLimit = 1;
            });
            #endregion

            var app = builder.Build();

            #region Seeding Data
            using var scope = app.Services.CreateScope();

            var service = scope.ServiceProvider;

            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();

            await RafiqIdentityContextSeeder.SeedRolesAsync(roleManager);

            var userManager = service.GetRequiredService<UserManager<AppUser>>();

            await RafiqIdentityContextSeeder.SeedUsersAsync(userManager);

            var context = service.GetRequiredService<RafiqContext>();

            await RafiqContextSeeder.SeedInfoAsync(context);
            #endregion

            #region Middlewares
            app.UseForwardedHeaders();

            app.UseMiddleware<ExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddlewares();
            }

            app.UseStaticFiles();

            app.UseStatusCodePagesWithReExecute("/errors/{0}");

            app.UseHttpsRedirection();

            app.UseCors("AllowFrontend");

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}
