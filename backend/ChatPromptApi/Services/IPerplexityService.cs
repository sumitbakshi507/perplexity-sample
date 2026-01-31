namespace ChatPromptApi.Services;

public interface IPerplexityService
{
    Task<Stream> GetStreamingResponseAsync(string message, string? model = null, string? documentContext = null, CancellationToken cancellationToken = default);
}
