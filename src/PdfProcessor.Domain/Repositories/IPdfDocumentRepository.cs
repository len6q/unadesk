using PdfProcessor.Domain.Entities;

namespace PdfProcessor.Domain.Repositories;

public interface IPdfDocumentRepository
{
    Task AddAsync(PdfDocument document, CancellationToken ct);
    Task<IReadOnlyList<PdfDocument>> GetAllAsync(CancellationToken ct);
    Task<PdfDocument?> GetByIdAsync(Guid id, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
