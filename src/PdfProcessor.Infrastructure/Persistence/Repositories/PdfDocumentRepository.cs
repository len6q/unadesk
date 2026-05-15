using Microsoft.EntityFrameworkCore;
using PdfProcessor.Domain.Entities;
using PdfProcessor.Domain.Repositories;
using PdfProcessor.Infrastructure.Persistence;

namespace PdfProcessor.Infrastructure.Persistence.Repositories;

public class PdfDocumentRepository(AppDbContext dbContext) : IPdfDocumentRepository
{
    public async Task AddAsync(PdfDocument document, CancellationToken ct)
    {
        dbContext.PdfDocuments.Add(document);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<PdfDocument>> GetAllAsync(CancellationToken ct) =>
        await dbContext.PdfDocuments
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(ct);

    public async Task<PdfDocument?> GetByIdAsync(Guid id, CancellationToken ct) =>
        await dbContext.PdfDocuments.FindAsync([id], ct);

    public async Task SaveChangesAsync(CancellationToken ct) =>
        await dbContext.SaveChangesAsync(ct);
}
