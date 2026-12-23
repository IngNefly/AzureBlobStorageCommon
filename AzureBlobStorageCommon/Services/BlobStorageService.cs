using System.Runtime.CompilerServices;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using AzureBlobStorageCommon.Interfaces;
using Model = AzureBlobStorageCommon.Models;

namespace AzureBlobStorageCommon.Services;

/// <summary>
/// Provides an Azure Blob Storage implementation of
/// <see cref="IBlobStorageService"/>.
/// </summary>
public sealed class BlobStorageService : IBlobStorageService
{
    #region Private Variables

    private readonly BlobServiceClient _blobServiceClient;
    private readonly string? _defaultContainerName;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="BlobStorageService"/> class.
    /// </summary>
    /// <param name="blobServiceClient">
    /// The Azure Blob Storage client used to communicate with the storage account.
    /// </param>
    /// <param name="defaultContainerName">
    /// An optional default container name used when no container is specified.
    /// </param>
    public BlobStorageService(BlobServiceClient blobServiceClient, string? defaultContainerName = null)
    {
        ArgumentNullException.ThrowIfNull(blobServiceClient);

        _blobServiceClient = blobServiceClient;
        _defaultContainerName = defaultContainerName;
    }

    #endregion

    #region Public Methods

    /// <inheritdoc/>
    public async Task<Uri> UploadAsync(string blobName, Stream content, string contentType = "application/octet-stream",
        bool overwrite = false, string? containerName = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);

        var blobClient = GetBlobClient(blobName, containerName);

        var options = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType },
            Conditions = overwrite ? null : new BlobRequestConditions { IfNoneMatch = ETag.All }
        };

        await blobClient.UploadAsync(content, options, cancellationToken);

        return blobClient.Uri;
    }

    /// <inheritdoc/>
    public async Task<Uri> UploadAsync(string blobName, byte[] content, string contentType = "application/octet-stream", bool overwrite = false,
        string? containerName = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        using var stream = new MemoryStream(content, writable: false);

        return await UploadAsync(blobName, stream, contentType, overwrite, containerName, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Stream> DownloadAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default)
    {
        var blobClient = GetBlobClient(blobName, containerName);
        var response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);

        return response.Value.Content;
    }

    /// <inheritdoc/>
    public async Task<byte[]> DownloadBytesAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default)
    {
        await using var stream = await DownloadAsync(blobName, containerName, cancellationToken);

        using var memoryStream = new MemoryStream();

        await stream.CopyToAsync(memoryStream, cancellationToken);

        return memoryStream.ToArray();
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default)
    {
        var blobClient = GetBlobClient(blobName, containerName);
        var response = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);

        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default)
    {
        var blobClient = GetBlobClient(blobName, containerName);
        var response = await blobClient.ExistsAsync(cancellationToken: cancellationToken);

        return response.Value;
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<Model.BlobInfo> ListAsync(string? containerName = null, string? prefix = null, [EnumeratorCancellation]
        CancellationToken cancellationToken = default)
    {
        var containerClient = GetContainerClient(containerName);
        var options = new GetBlobsOptions
        {
            Traits = BlobTraits.None,
            States = BlobStates.None,
            Prefix = prefix
        };

        await foreach (var blob in containerClient.GetBlobsAsync(options, cancellationToken))
        {
            yield return new Model.BlobInfo(blob.Name, blob.Properties.ContentType, blob.Properties.ContentLength,
                blob.Properties.LastModified);
        }
    }

    /// <inheritdoc/>
    public async Task CreateContainerAsync(string? containerName = null, CancellationToken cancellationToken = default)
    {
        var containerClient = GetContainerClient(containerName);

        await containerClient.CreateIfNotExistsAsync(publicAccessType: PublicAccessType.None, cancellationToken: cancellationToken);
    }

    /// <inheritdoc/>
    public Uri GenerateReadSasUri(string blobName, TimeSpan expiration, string? containerName = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(expiration, TimeSpan.Zero);

        var blobClient = GetBlobClient(blobName, containerName);

        if (!blobClient.CanGenerateSasUri) throw new InvalidOperationException("The configured credentials cannot generate a service SAS.");

        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = blobClient.BlobContainerName,
            BlobName = blobClient.Name,
            Resource = "b",
            Protocol = SasProtocol.Https,
            ExpiresOn = DateTimeOffset.UtcNow.Add(expiration)
        };

        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        return blobClient.GenerateSasUri(sasBuilder);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Resolves the specified or default container name and
    /// retrieves its corresponding blob container client.
    /// </summary>
    /// <param name="containerName">
    /// An optional container name that overrides the configured default.
    /// </param>
    /// <returns>A client for the resolved blob container.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no container name is specified or configured.
    /// </exception>
    private BlobContainerClient GetContainerClient(string? containerName = null)
    {
        var resolvedContainerName = string.IsNullOrWhiteSpace(containerName) ? _defaultContainerName : containerName;

        return string.IsNullOrWhiteSpace(resolvedContainerName) ? 
            throw new InvalidOperationException("No blob container has been specified or configured.") : 
            _blobServiceClient.GetBlobContainerClient(resolvedContainerName);
    }

    /// <summary>
    /// Retrieves a client for a specific blob within the resolved container.
    /// </summary>
    /// <param name="blobName">The name or virtual path of the blob.</param>
    /// <param name="containerName">
    /// An optional container name that overrides the configured default.
    /// </param>
    /// <returns>A client for the specified blob.</returns>
    private BlobClient GetBlobClient(string blobName, string? containerName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(blobName);

        return GetContainerClient(containerName).GetBlobClient(blobName);
    }

    #endregion
}