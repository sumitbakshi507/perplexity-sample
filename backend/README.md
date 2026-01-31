# Backend - Chat Prompt API

.NET Core Web API backend with Perplexity AI integration, streaming support, and document search capabilities.

## Quick Start

```bash
cd ChatPromptApi
dotnet restore
dotnet run
```

The API will be available at `http://localhost:5000`

## Configuration

Before running, configure your Perplexity API key in `appsettings.Development.json`:

```json
{
  "Perplexity": {
    "ApiKey": "YOUR_API_KEY_HERE"
  }
}
```

See [PERPLEXITY_SETUP.md](PERPLEXITY_SETUP.md) for detailed setup instructions.

## Endpoints

### Chat
- `POST /api/chat/stream` - Stream AI chat responses
  - Body: `{ message, model?, documentIds? }`

### Documents
- `POST /api/document/upload` - Upload document (PDF, DOCX, XLSX)
- `GET /api/document` - List all uploaded documents
- `GET /api/document/{id}` - Get document details
- `GET /api/document/text/{id}` - Get extracted text
- `DELETE /api/document/{id}` - Delete document

## Features

- ✅ **Perplexity AI Integration** - Real-time AI responses
- ✅ **Streaming Responses** - Word-by-word streaming for better UX
- ✅ **Model Selection** - Choose from 3 AI model tiers
- ✅ **Document Search** - Upload and query PDF, DOCX, XLSX files
- ✅ **Automatic Text Extraction** - Parse documents for AI context
- ✅ **CORS Enabled** - Ready for frontend integration
- ✅ **Error Handling** - Comprehensive logging and error management

## Technology Stack

- .NET 8.0
- ASP.NET Core Web API
- PdfPig (PDF parsing)
- DocumentFormat.OpenXml (Office document parsing)
- HttpClient (Perplexity API integration)

## Documentation

- [Perplexity Setup Guide](PERPLEXITY_SETUP.md)
- [Document Search Feature](../DOCUMENT_SEARCH_FEATURE.md)
- [Model Selection Feature](../MODEL_SELECTION_FEATURE.md)
