using Microsoft.AspNetCore.Mvc;
using ChatPromptApi.Models;
using ChatPromptApi.Services;
using System.Text;
using System.Text.Json;

namespace ChatPromptApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly ILogger<ChatController> _logger;
    private readonly IPerplexityService _perplexityService;

    public ChatController(
        ILogger<ChatController> logger,
        IPerplexityService perplexityService)
    {
        _logger = logger;
        _perplexityService = perplexityService;
    }

    [HttpPost("stream")]
    public async Task StreamResponse([FromBody] ChatRequest request)
    {
        _logger.LogInformation("Received message: {Message}", request.Message);

        // Set response headers for streaming
        Response.Headers.Add("Content-Type", "text/plain; charset=utf-8");
        Response.Headers.Add("Cache-Control", "no-cache");
        Response.Headers.Add("Connection", "keep-alive");

        try
        {
            // Get document context if document IDs are provided
            string? documentContext = null;
            if (request.DocumentIds != null && request.DocumentIds.Any())
            {
                documentContext = DocumentController.GetDocumentsText(request.DocumentIds);
                _logger.LogInformation(
                    "Including {Count} documents in chat context", 
                    request.DocumentIds.Count);
            }

            // Get streaming response from Perplexity
            var stream = await _perplexityService.GetStreamingResponseAsync(
                request.Message,
                request.Model,
                documentContext,
                HttpContext.RequestAborted);

            await ProcessPerplexityStreamAsync(stream);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Perplexity response");
            var errorMessage = "An error occurred while processing your request.";
            var bytes = Encoding.UTF8.GetBytes(errorMessage);
            await Response.Body.WriteAsync(bytes);
            await Response.Body.FlushAsync();
        }
    }

    private async Task ProcessPerplexityStreamAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);
        
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            
            if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data: "))
                continue;

            var data = line.Substring(6); // Remove "data: " prefix
            
            if (data == "[DONE]")
                break;

            try
            {
                var response = JsonSerializer.Deserialize<PerplexityResponse>(
                    data,
                    new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });

                if (response?.Choices != null && response.Choices.Count > 0)
                {
                    var content = response.Choices[0].Delta?.Content;
                    if (!string.IsNullOrEmpty(content))
                    {
                        var bytes = Encoding.UTF8.GetBytes(content);
                        await Response.Body.WriteAsync(bytes);
                        await Response.Body.FlushAsync();
                    }
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to parse Perplexity response chunk: {Data}", data);
            }
        }
    }
}
