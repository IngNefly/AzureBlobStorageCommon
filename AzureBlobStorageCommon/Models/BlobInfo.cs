namespace AzureBlobStorageCommon.Models;

/// <summary>
/// Represents the descriptive information of a blob stored
/// in Azure Blob Storage.
/// </summary>
/// <param name="Name">
/// The name or virtual path of the blob.
/// </param>
/// <param name="ContentType">
/// The MIME type of the blob, if available.
/// </param>
/// <param name="ContentLength">
/// The size of the blob in bytes, if available.
/// </param>
/// <param name="LastModified">
/// The date and time when the blob was last modified, if available.
/// </param>
public sealed record BlobInfo(
    string Name,
    string? ContentType,
    long? ContentLength,
    DateTimeOffset? LastModified
);