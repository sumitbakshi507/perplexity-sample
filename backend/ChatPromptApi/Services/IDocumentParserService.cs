namespace ChatPromptApi.Services;

public interface IDocumentParserService
{
    Task<string> ExtractTextAsync(Stream fileStream, string fileName);
    bool IsSupportedFileType(string fileName);
}
