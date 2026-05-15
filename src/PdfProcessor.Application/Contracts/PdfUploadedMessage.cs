namespace PdfProcessor.Application.Contracts;

public record PdfUploadedMessage(
    Guid DocumentId,
    string FilePath,
    string FileName
);
