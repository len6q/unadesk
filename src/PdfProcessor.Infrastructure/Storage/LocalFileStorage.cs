using Microsoft.Extensions.Options;
using PdfProcessor.Application.Interfaces;

namespace PdfProcessor.Infrastructure.Storage;

public class LocalFileStorage(IOptions<StorageSettings> settings) : IFileStorage
{
    private readonly string _basePath = settings.Value.BasePath;

    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken ct)
    {
        Directory.CreateDirectory(_basePath);

        var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
        var filePath = Path.Combine(_basePath, uniqueFileName);

        await using var fileStream = File.Create(filePath);
        await content.CopyToAsync(fileStream, ct);

        return filePath;
    }
}
