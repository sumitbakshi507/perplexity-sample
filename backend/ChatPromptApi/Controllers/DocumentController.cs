using Microsoft.AspNetCore.Mvc;
using ChatPromptApi.Models;
using ChatPromptApi.Services;
using System.Collections.Concurrent;

namespace ChatPromptApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentController : ControllerBase
{
    private readonly ILogger<DocumentController> _logger;
    private readonly IDocumentParserService _documentParser;
    
    // In-memory storage for demo purposes. In production, use a database.
    private static readonly ConcurrentDictionary<string, DocumentUpload> Documents = new();
    private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

    public DocumentController(
        ILogger<DocumentController> logger,
        IDocumentParserService documentParser)
    {
        _logger = logger;
        _documentParser = documentParser;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(MaxFileSize)]
    public async Task<ActionResult<DocumentUploadResponse>> UploadDocument(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded");
        }

        if (file.Length > MaxFileSize)
        {
            return BadRequest($"File size exceeds maximum allowed size of {MaxFileSize / 1024 / 1024}MB");
        }

        if (!_documentParser.IsSupportedFileType(file.FileName))
        {
            return BadRequest("Unsupported file type. Please upload PDF, DOCX, or XLSX files.");
        }

        try
        {
            string extractedText;
            using (var stream = file.OpenReadStream())
            {
                extractedText = await _documentParser.ExtractTextAsync(stream, file.FileName);
            }

            var document = new DocumentUpload
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                FileSize = file.Length,
                ExtractedText = extractedText
            };

            Documents[document.Id] = document;

            _logger.LogInformation(
                "Document uploaded: {FileName} (ID: {DocumentId}, Size: {FileSize} bytes, Characters: {CharCount})",
                document.FileName,
                document.Id,
                document.FileSize,
                extractedText.Length);

            var response = new DocumentUploadResponse
            {
                Id = document.Id,
                FileName = document.FileName,
                FileSize = document.FileSize,
                UploadedAt = document.UploadedAt,
                CharacterCount = extractedText.Length
            };

            return Ok(response);
        }
        catch (NotSupportedException ex)
        {
            _logger.LogWarning(ex, "Unsupported file format: {FileName}", file.FileName);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing document: {FileName}", file.FileName);
            return StatusCode(500, "Error processing document. Please try again.");
        }
    }

    [HttpGet]
    public ActionResult<IEnumerable<DocumentUploadResponse>> GetDocuments()
    {
        var documents = Documents.Values
            .OrderByDescending(d => d.UploadedAt)
            .Select(d => new DocumentUploadResponse
            {
                Id = d.Id,
                FileName = d.FileName,
                FileSize = d.FileSize,
                UploadedAt = d.UploadedAt,
                CharacterCount = d.ExtractedText.Length
            });

        return Ok(documents);
    }

    [HttpGet("{id}")]
    public ActionResult<DocumentUploadResponse> GetDocument(string id)
    {
        if (!Documents.TryGetValue(id, out var document))
        {
            return NotFound();
        }

        var response = new DocumentUploadResponse
        {
            Id = document.Id,
            FileName = document.FileName,
            FileSize = document.FileSize,
            UploadedAt = document.UploadedAt,
            CharacterCount = document.ExtractedText.Length
        };

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteDocument(string id)
    {
        if (!Documents.TryRemove(id, out var document))
        {
            return NotFound();
        }

        _logger.LogInformation("Document deleted: {FileName} (ID: {DocumentId})", document.FileName, document.Id);
        return NoContent();
    }

    [HttpGet("text/{id}")]
    public ActionResult<string> GetDocumentText(string id)
    {
        if (!Documents.TryGetValue(id, out var document))
        {
            return NotFound();
        }

        return Ok(new { text = document.ExtractedText });
    }

    // Internal method to get document text for chat context
    internal static string? GetDocumentTextById(string id)
    {
        return Documents.TryGetValue(id, out var document) ? document.ExtractedText : null;
    }

    // Internal method to get multiple documents text
    internal static string GetDocumentsText(IEnumerable<string> documentIds)
    {
        var texts = new List<string>();
        foreach (var id in documentIds)
        {
            if (Documents.TryGetValue(id, out var document))
            {
                texts.Add($"=== Document: {document.FileName} ===\n{document.ExtractedText}\n");
            }
        }
        return string.Join("\n", texts);
    }
}
