using Azure.Storage.Blobs;
using AzureBlobStorageCommon.Interfaces;
using AzureBlobStorageCommon.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AzureBlobStorageCommon.Extensions;

/// <summary>
/// Provides extension methods for registering Azure Blob Storage
/// services within the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{

    /// <summary>
    /// Registers the Azure Blob Storage service using a connection string.
    /// </summary>
    /// <param name="services">
    /// The service collection to which the service will be registered.
    /// </param>
    /// <param name="connectionString">
    /// The Azure Storage account connection string.
    /// </param>
    /// <param name="defaultContainerName">
    /// An optional default container name used by storage operations.
    /// </param>
    /// <returns>
    /// The service collection for chaining additional registrations.
    /// </returns>
    public static IServiceCollection AddBlobStorage(this IServiceCollection services, string connectionString, string? defaultContainerName = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        return services.AddBlobStorage(new BlobServiceClient(connectionString), defaultContainerName);
    }

    /// <summary>
    /// Registers the Azure Blob Storage service using an existing
    /// <see cref="BlobServiceClient"/> instance.
    /// </summary>
    /// <param name="services">
    /// The service collection to which the service will be registered.
    /// </param>
    /// <param name="blobServiceClient">
    /// A preconfigured Azure Blob Storage client.
    /// </param>
    /// <param name="defaultContainerName">
    /// An optional default container name used by storage operations.
    /// </param>
    /// <returns>
    /// The service collection for chaining additional registrations.
    /// </returns>
    public static IServiceCollection AddBlobStorage(this IServiceCollection services, BlobServiceClient blobServiceClient, string? defaultContainerName = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(blobServiceClient);

        services.AddSingleton<IBlobStorageService>(_ => new BlobStorageService(blobServiceClient, defaultContainerName));

        return services;
    }
}