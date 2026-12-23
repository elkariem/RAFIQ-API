using Azure.Identity;
using Azure.Storage.Blobs;
using RAFIQ.Application.Services.Storage;
using RAFIQ.Infrastructure.Services.Storage;

namespace RAFIQ.APIs.Extentions
{
    public static class StorageServicesExtention
    {
        public static IServiceCollection AddStorageServices(this IServiceCollection services, IConfiguration configuration)
        {
            var accountUri = configuration["AzureStorage:AccountUri"];

            //services.AddSingleton(new BlobServiceClient(new Uri(accountUri!),new AzureCliCredential()));
            services.AddSingleton(new BlobServiceClient(configuration["AzureStorage:ConnectionString"]));

            services.AddScoped<IVideoStorageService, AzureVideoStorageService>();

            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            return services;
        }
    }
}
