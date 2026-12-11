using FinDavos.Data.Application.Interfaces;

namespace FinDavos.Data.Infrastructure.Storage;

public sealed class LocalFileStorageService(string? rootPath = null) : IFileStorageService
{
    private readonly string _rootPath = rootPath ?? Path.Combine(AppContext.BaseDirectory, "uploads");

    public async Task<string> SaveAsync(Stream stream, string sanitizedFileName, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_rootPath);
        var fullPath = Path.Combine(_rootPath, Path.GetFileName(sanitizedFileName));
        await using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await stream.CopyToAsync(fs, cancellationToken);
        return fullPath;
    }

    public Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(storagePath))
        {
            throw new FileNotFoundException("Dataset file not found.", storagePath);
        }

        Stream stream = new FileStream(storagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }
}
