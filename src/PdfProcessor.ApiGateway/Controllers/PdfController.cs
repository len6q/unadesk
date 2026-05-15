using Microsoft.AspNetCore.Mvc;
using PdfProcessor.Application.Services;

namespace PdfProcessor.ApiGateway.Controllers;

[ApiController]
[Route("api/pdf")]
public class PdfController(IPdfDocumentService service) : ControllerBase
{
    /// <summary>
    /// Загружает PDF-документ и ставит его в очередь на обработку.
    /// </summary>
    /// <param name="file">PDF-файл (максимальный размер 50 МБ).</param>
    /// <param name="ct">Токен отмены.</param>
    /// <response code="201">Документ успешно загружен. Возвращает созданный документ.</response>
    /// <response code="400">Файл пустой или не является PDF.</response>
    [HttpPost]
    [RequestSizeLimit(50 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0)
            return BadRequest("File cannot be empty.");

        if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only PDF files are accepted.");

        await using var stream = file.OpenReadStream();
        var result = await service.UploadAsync(stream, file.FileName, ct);

        return CreatedAtAction(nameof(GetContent), new { id = result.Id }, result);
    }

    /// <summary>
    /// Возвращает список всех загруженных PDF-документов с их статусами обработки.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <response code="200">Список документов.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var documents = await service.GetAllAsync(ct);
        return Ok(documents);
    }

    /// <summary>
    /// Возвращает извлечённый текст указанного PDF-документа.
    /// </summary>
    /// <param name="id">Идентификатор документа.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <response code="200">Документ найден. Возвращает статус и извлечённый текст.</response>
    /// <response code="404">Документ с указанным идентификатором не найден.</response>
    [HttpGet("{id:guid}/content")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetContent(Guid id, CancellationToken ct)
    {
        var content = await service.GetContentAsync(id, ct);
        return content is null ? NotFound() : Ok(content);
    }
}
