using PdfProcessor.Application.DTOs;

namespace PdfProcessor.Application.Services;

public interface IPdfDocumentService
{
    Task<PdfDocumentDto> UploadAsync(Stream fileStream, string fileName, CancellationToken ct);
    Task<IReadOnlyList<PdfDocumentDto>> GetAllAsync(CancellationToken ct);
    Task<PdfContentDto?> GetContentAsync(Guid id, CancellationToken ct);
}
