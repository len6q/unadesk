using PdfProcessor.Domain.Enums;

namespace PdfProcessor.Domain.Entities;

public class PdfDocument
{
    private PdfDocument() { }
    
    public Guid Id { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string FilePath { get; private set; } = string.Empty;
    public DocumentStatus Status { get; private set; }
    public string? ExtractedText { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    
    public static PdfDocument Create(string fileName, string filePath) =>
        new()
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            FilePath = filePath,
            Status = DocumentStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

    public void Process()
    {
        Status = DocumentStatus.Processing;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete(string extractedText)
    {
        Status = DocumentStatus.Completed;
        ExtractedText = extractedText;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Fail(string errorMessage)
    {
        Status = DocumentStatus.Failed;
        ErrorMessage = errorMessage;
        UpdatedAt = DateTime.UtcNow;
    }
}
