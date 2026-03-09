using Azure.Storage.Blobs;
using System.Text;

public class BlobService
{
    private readonly string _connectionString;
    private readonly string _container;
    private readonly string _blobName;

    public BlobService()
    {
        _connectionString = Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING");
        _container = Environment.GetEnvironmentVariable("BLOB_CONTAINER");
        _blobName = Environment.GetEnvironmentVariable("BLOB_NAME");
    }

    public async Task<string> DownloadTextFileAsync()
    {
        var client = new BlobClient(_connectionString, _container, _blobName);

        using var stream = new MemoryStream();
        await client.DownloadToAsync(stream);

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}