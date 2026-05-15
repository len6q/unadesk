using PdfProcessor.Application.Contracts;
using PdfProcessor.Domain.Repositories;
using PdfProcessor.Worker.Pdf;

namespace PdfProcessor.Worker.Processing;

public class DocumentProcessor(
    IPdfDocumentRepository repository,
    IPdfTextExtractor textExtractor,
    ILogger<DocumentProcessor> logger
) : IDocumentProcessor
{
    public async Task ProcessAsync(PdfUploadedMessage message, CancellationToken ct)
    {
        logger.LogInformation("Processing document {DocumentId}: {FileName}", message.DocumentId, message.FileName);

        var document = await repository.GetByIdAsync(message.DocumentId, ct);
        if (document is null)
        {
            logger.LogWarning("Document {DocumentId} not found in database, skipping.", message.DocumentId);
            return;
        }

        document.Process();
        await repository.SaveChangesAsync(ct);

        try
        {
            var extractedText = textExtractor.Extract(document.FilePath);

            document.Complete(extractedText);
            await repository.SaveChangesAsync(ct);

            logger.LogInformation("Document {DocumentId} processed successfully.", message.DocumentId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process document {DocumentId}.", message.DocumentId);

            document.Fail(ex.Message);
            await repository.SaveChangesAsync(ct);
        }
    }
}
