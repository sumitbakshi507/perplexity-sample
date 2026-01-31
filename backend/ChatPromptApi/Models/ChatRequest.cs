namespace ChatPromptApi.Models;

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public string? Model { get; set; }
    public List<string>? DocumentIds { get; set; }
}
