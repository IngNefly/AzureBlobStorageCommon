using AzureBlobStorageCommon.Models;

namespace AzureBlobStorageCommon.Interfaces;

/// <summary>
/// Defines operations for managing blobs and containers in Azure Blob Storage.
/// </summary>
public interface IBlobStorageService
{
    /// <summary>
    /// Uploads a stream to Azure Blob Storage.
    /// </summary>
    /// <param name="blobName">The name or virtual path of the blob.</param>
    /// <param name="content">The readable stream containing the data to upload.</param>
    /// <param name="contentType">The MIME type of the blob.</param>
    /// <param name="overwrite">Whether an existing blob can be overwritten.</param>
    /// <param name="containerName">The target container name. If omitted, the configured default container is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The URI of the uploaded blob.</returns>
    Task<Uri> UploadAsync(string blobName, Stream content, string contentType = "application/octet-stream",
        bool overwrite = false, string? containerName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a byte array to Azure Blob Storage.
    /// </summary>
    /// <param name="blobName">The name or virtual path of the blob.</param>
    /// <param name="content">The byte array containing the data to upload.</param>
    /// <param name="contentType">The MIME type of the blob.</param>
    /// <param name="overwrite">Whether an existing blob can be overwritten.</param>
    /// <param name="containerName">The target container name. If omitted, the configured default container is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The URI of the uploaded blob.</returns>
    Task<Uri> UploadAsync(string blobName, byte[] content, string contentType = "application/octet-stream", bool overwrite = false,
        string? containerName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the contents of a blob as a readable stream.
    /// </summary>
    /// <param name="blobName">The name or virtual path of the blob.</param>
    /// <param name="containerName">The source container name. If omitted, the configured default container is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A readable stream containing the blob data.</returns>
    /// <remarks>
    /// The caller is responsible for disposing the returned stream.
    /// </remarks>
    Task<Stream> DownloadAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the contents of a blob as a byte array.
    /// </summary>
    /// <param name="blobName">
    /// The name or virtual path of the blob.
    /// </param>
    /// <param name="containerName">
    /// The source container name. If omitted, the configured default container is used.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the operation.
    /// </param>
    /// <returns>A byte array containing the blob data.</returns>
    Task<byte[]> DownloadBytesAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a blob if it exists in the specified container.
    /// </summary>
    /// <param name="blobName">The name or virtual path of the blob to delete.</param>
    /// <param name="containerName">The target container name. If omitted, the configured default container is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// True if the blob was deleted; otherwise, false if the blob did not exist.
    /// </returns>
    Task<bool> DeleteAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether a blob exists in the specified container.
    /// </summary>
    /// <param name="blobName">The name or virtual path of the blob.</param>
    /// <param name="containerName">The target container name. If omitted, the configured default container is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>True if the blob exists; otherwise, false.</returns>
    Task<bool> ExistsAsync(string blobName, string? containerName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an asynchronous sequence of blobs from a container.
    /// </summary>
    /// <param name="containerName">The container to list. If omitted, the configured default container is used.</param>
    /// <param name="prefix">An optional prefix used to filter blob names.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>An asynchronous sequence of blob information.</returns>
    IAsyncEnumerable<BlobInfo> ListAsync(string? containerName = null, string? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a private blob container if it does not already exist.
    /// </summary>
    /// <param name="containerName">The name of the container to create. If omitted, the configured default container is used.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task CreateContainerAsync(string? containerName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a temporary read-only Shared Access Signature (SAS) URI for a blob.
    /// </summary>
    /// <param name="blobName">The name or virtual path of the blob.</param>
    /// <param name="expiration">The duration for which the SAS URI remains valid.</param>
    /// <param name="containerName">The target container name. If omitted, the configured default container is used.</param>
    /// <returns>A time-limited URI granting read access to the blob.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the expiration duration is zero or negative.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the configured credentials cannot generate a service SAS
    /// or no container name is available.
    /// </exception>
    Uri GenerateReadSasUri(string blobName, TimeSpan expiration, string? containerName = null);
}