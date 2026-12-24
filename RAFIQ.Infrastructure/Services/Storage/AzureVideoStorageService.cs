using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Configuration;
using RAFIQ.Application.Services.Storage;
using System.Net;

namespace RAFIQ.Infrastructure.Services.Storage
{
    public class AzureVideoStorageService : IVideoStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public AzureVideoStorageService(BlobServiceClient blobServiceClient, IConfiguration configuration)
        {
            var containerName = configuration["AzureStorage:ContainerName"];

            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        }

        public async Task<string> UploadAsync(Stream video, string contentType, string fileName ,CancellationToken cancellationToken = default)
        {
            var extension = Path.GetExtension(fileName);

            var storageKey = $"test/{Guid.NewGuid():N}{extension}";

            var blobClient = _containerClient.GetBlobClient(storageKey);

            var options = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            };

            video.Position = 0;

            await blobClient.UploadAsync(video, options, cancellationToken);

            return storageKey;
        }

        public async Task<bool> DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
        {
            var blobClient = _containerClient.GetBlobClient(storageKey);

            var response = await blobClient.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: cancellationToken);

            return response.Value;
        }

        public async Task<string> GenerateReadSasUrlAsync(string storageKey, string clientIp, int expirationMinutes = 15)
        {
            if (!IPAddress.TryParse(clientIp, out var parsedIp))
                throw new Exception("Invalid client IP address.");

            if (IPAddress.IsLoopback(parsedIp))
                throw new Exception("Loopback IP cannot be used for SAS restriction.");

            if (parsedIp.IsIPv4MappedToIPv6)
            {
                parsedIp = parsedIp.MapToIPv4();
            }

            if (parsedIp.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
                throw new Exception("Only IPv4 addresses are supported for this SAS IP restriction.");

            if (expirationMinutes <= 0 || expirationMinutes > 10080)
                throw new Exception("Expiration must be between 1 minute and 7 days.");

            var startsOn = DateTimeOffset.UtcNow.AddMinutes(-5);

            var expiresOn = DateTimeOffset.UtcNow.AddMinutes(expirationMinutes);

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = _containerClient.Name,
                BlobName = storageKey,
                Resource = "b",
                StartsOn = startsOn,
                ExpiresOn = expiresOn,
                Protocol = SasProtocol.Https,
                IPRange = new SasIPRange(parsedIp)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var blobClient = _containerClient.GetBlobClient(storageKey);

            var sasUri = blobClient.GenerateSasUri(sasBuilder);

            return sasUri.ToString();
        }
    }
}
