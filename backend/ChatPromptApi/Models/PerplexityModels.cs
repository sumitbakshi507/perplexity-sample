namespace ChatPromptApi.Models;

public class PerplexityRequest
{
    public string Model { get; set; } = string.Empty;
    public List<PerplexityMessage> Messages { get; set; } = new();
    public bool Stream { get; set; } = true;
    public double Temperature { get; set; } = 0.7;
    public int MaxTokens { get; set; } = 1024;
}

public class PerplexityMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class PerplexityResponse
{
    public string Id { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public List<PerplexityChoice> Choices { get; set; } = new();
}

public class PerplexityChoice
{
    public int Index { get; set; }
    public PerplexityMessage Delta { get; set; } = new();
    public string FinishReason { get; set; } = string.Empty;
}
