# AzureBlobStorage

Reusable Azure Blob Storage library for .NET 11.

## Registration

```csharp
builder.Services.AddBlobStorage(
    connectionString: connectionString,
    defaultContainerName: "documents");
```

## Upload a blob

```csharp
await blobStorage.UploadAsync(
    blobName: "document.pdf",
    content: stream,
    contentType: "application/pdf");
```

## Features

- Upload and download blobs.
- Delete blobs.
- Check blob existence.
- List blobs with prefix filtering.
- Create private containers.
- Generate temporary read-only service SAS URLs.
- Optional default container.
- Dependency injection.
