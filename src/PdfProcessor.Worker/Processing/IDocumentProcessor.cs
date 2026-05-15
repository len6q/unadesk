using PdfProcessor.Application.Contracts;

namespace PdfProcessor.Worker.Processing;

public interface IDocumentProcessor
{
    Task ProcessAsync(PdfUploadedMessage message, CancellationToken ct);
}
