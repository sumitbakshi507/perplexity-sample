using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ChatPromptApi.Models;

namespace ChatPromptApi.Services;

public class PerplexityService : IPerplexityService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PerplexityService> _logger;

    public PerplexityService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<PerplexityService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;

        var apiKey = _configuration["Perplexity:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("Perplexity API key is not configured.");
        }

        _httpClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", apiKey);
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<Stream> GetStreamingResponseAsync(
        string message,
        string? model = null,
        string? documentContext = null,
        CancellationToken cancellationToken = default)
    {
        var apiUrl = _configuration["Perplexity:ApiUrl"] 
            ?? "https://api.perplexity.ai/chat/completions";
        var selectedModel = model 
            ?? _configuration["Perplexity:Model"] 
            ?? "llama-3.1-sonar-small-128k-online";

        var systemMessage = "You are a helpful AI assistant.";
        if (!string.IsNullOrEmpty(documentContext))
        {
            systemMessage += " You have access to the following documents for context:\n\n" + documentContext;
        }

        var request = new PerplexityRequest
        {
            Model = selectedModel,
            Messages = new List<PerplexityMessage>
            {
                new PerplexityMessage 
                { 
                    Role = "system", 
                    Content = systemMessage
                },
                new PerplexityMessage 
                { 
                    Role = "user", 
                    Content = message 
                }
            },
            Stream = true,
            Temperature = 0.7,
            MaxTokens = 1024
        };

        var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });

        _logger.LogInformation("Sending request to Perplexity API: {Model}", selectedModel);

        const int maxRetries = 3;
        int attempt = 0;
        Exception? lastException = null;

        while (attempt < maxRetries)
        {
            attempt++;
            
            try
            {
                // Create new content for each attempt
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                if (attempt > 1)
                {
                    var delayMs = (int)Math.Pow(2, attempt - 1) * 1000; // Exponential backoff: 2s, 4s
                    _logger.LogInformation(
                        "Retry attempt {Attempt} of {MaxRetries} after {DelayMs}ms delay", 
                        attempt, 
                        maxRetries, 
                        delayMs);
                    await Task.Delay(delayMs, cancellationToken);
                }

                var response = await _httpClient.PostAsync(
                    apiUrl, 
                    content, 
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    
                    // Retry on server errors (5xx) or rate limiting (429)
                    if ((int)response.StatusCode >= 500 || response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        _logger.LogWarning(
                            "Perplexity API returned {StatusCode} on attempt {Attempt}: {Error}", 
                            response.StatusCode,
                            attempt,
                            errorContent);
                        
                        if (attempt < maxRetries)
                        {
                            lastException = new HttpRequestException(
                                $"Perplexity API returned {response.StatusCode}: {errorContent}");
                            continue; // Retry
                        }
                    }
                    
                    // Don't retry on client errors (4xx except 429)
                    _logger.LogError(
                        "Perplexity API error: {StatusCode} - {Error}", 
                        response.StatusCode, 
                        errorContent);
                    throw new HttpRequestException(
                        $"Perplexity API returned {response.StatusCode}: {errorContent}");
                }

                _logger.LogInformation("Perplexity API call succeeded on attempt {Attempt}", attempt);
                return await response.Content.ReadAsStreamAsync(cancellationToken);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                // Timeout - retry
                _logger.LogWarning(ex, "Perplexity API timeout on attempt {Attempt} of {MaxRetries}", attempt, maxRetries);
                lastException = ex;
                
                if (attempt >= maxRetries)
                    break;
            }
            catch (HttpRequestException ex)
            {
                // Network error - retry
                _logger.LogWarning(ex, "Perplexity API network error on attempt {Attempt} of {MaxRetries}", attempt, maxRetries);
                lastException = ex;
                
                if (attempt >= maxRetries)
                    break;
            }
            catch (Exception ex)
            {
                // Other exceptions - don't retry
                _logger.LogError(ex, "Error calling Perplexity API on attempt {Attempt}", attempt);
                throw;
            }
        }

        // All retries exhausted
        _logger.LogError(lastException, "Perplexity API failed after {MaxRetries} attempts", maxRetries);
        throw lastException ?? new HttpRequestException("Perplexity API call failed after all retry attempts");
    }
    }