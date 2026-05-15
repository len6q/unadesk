using PdfProcessor.Domain.Enums;

namespace PdfProcessor.Application.DTOs;

public record PdfContentDto(
    Guid Id,
    string FileName,
    DocumentStatus Status,
    string? ExtractedText,
    string? ErrorMessage
);
