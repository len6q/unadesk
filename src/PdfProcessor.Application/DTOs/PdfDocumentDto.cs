using PdfProcessor.Domain.Enums;

namespace PdfProcessor.Application.DTOs;

public record PdfDocumentDto(
    Guid Id,
    string FileName,
    DocumentStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
