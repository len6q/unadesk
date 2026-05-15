using PdfProcessor.Application.Contracts;
using PdfProcessor.Application.DTOs;
using PdfProcessor.Application.Interfaces;
using PdfProcessor.Domain.Entities;
using PdfProcessor.Domain.Repositories;

namespace PdfProcessor.Application.Services;

public class PdfDocumentService(
    IPdfDocumentRepository repository,
    IFileStorage fileStorage,
    IMessagePublisher publisher
) : IPdfDocumentService
{
    public async Task<PdfDocumentDto> UploadAsync(Stream fileStream, string fileName, CancellationToken ct)
    {
        var filePath = await fileStorage.SaveAsync(fileStream, fileName, ct);
        var document = PdfDocument.Create(fileName, filePath);

        await repository.AddAsync(document, ct);
        await publisher.PublishAsync(new PdfUploadedMessage(document.Id, document.FilePath, document.FileName), ct);

        return MapToDto(document);
    }

    public async Task<IReadOnlyList<PdfDocumentDto>> GetAllAsync(CancellationToken ct)
    {
        var documents = await repository.GetAllAsync(ct);
        return documents.Select(MapToDto).ToList();
    }

    public async Task<PdfContentDto?> GetContentAsync(Guid id, CancellationToken ct)
    {
        var document = await repository.GetByIdAsync(id, ct);
        return document is null ? null : MapToContentDto(document);
    }

    private static PdfDocumentDto MapToDto(PdfDocument d) =>
        new(d.Id, d.FileName, d.Status, d.CreatedAt, d.UpdatedAt);

    private static PdfContentDto MapToContentDto(PdfDocument d) =>
        new(d.Id, d.FileName, d.Status, d.ExtractedText, d.ErrorMessage);
}
