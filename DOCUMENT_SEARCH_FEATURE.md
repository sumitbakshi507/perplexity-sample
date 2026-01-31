# Document Search Feature

## Overview
The Chat Prompt application now supports document upload and search functionality. Users can upload PDF, DOCX, and XLSX files, and the AI will use the document content as context when answering questions.

## Supported File Types
- **PDF** (.pdf) - Text extraction from PDF documents
- **Word** (.docx) - Microsoft Word documents (OpenXML format)
- **Excel** (.xlsx) - Microsoft Excel spreadsheets (OpenXML format)

**Note:** Legacy formats (.doc, .xls) are not supported. Please convert to modern formats.

## Features

### Backend
- ✅ File upload with validation (max 10MB)
- ✅ Automatic text extraction from documents
- ✅ In-memory document storage (easily replaceable with database)
- ✅ Document management (list, get, delete)
- ✅ Context injection into AI prompts
- ✅ Support for multiple documents per query

### Frontend
- ✅ Drag-and-drop file upload
- ✅ Click to browse file selection
- ✅ Document list with file details
- ✅ Remove documents functionality
- ✅ Visual feedback during upload
- ✅ Document count badge in header
- ✅ Disabled state during AI streaming

## API Endpoints

### Upload Document
```http
POST /api/document/upload
Content-Type: multipart/form-data

file: [binary file data]
```

**Response:**
```json
{
  "id": "guid",
  "fileName": "document.pdf",
  "fileSize": 1024000,
  "uploadedAt": "2026-01-31T12:00:00Z",
  "characterCount": 5432
}
```

### List Documents
```http
GET /api/document
```

**Response:**
```json
[
  {
    "id": "guid",
    "fileName": "document.pdf",
    "fileSize": 1024000,
    "uploadedAt": "2026-01-31T12:00:00Z",
    "characterCount": 5432
  }
]
```

### Get Document
```http
GET /api/document/{id}
```

### Get Document Text
```http
GET /api/document/text/{id}
```

**Response:**
```json
{
  "text": "extracted document text..."
}
```

### Delete Document
```http
DELETE /api/document/{id}
```

### Chat with Documents
```http
POST /api/chat/stream
Content-Type: application/json

{
  "message": "What does the document say about revenue?",
  "model": "llama-3.1-sonar-small-128k-online",
  "documentIds": ["doc-id-1", "doc-id-2"]
}
```

## Usage

### Web UI

1. **Upload Documents**
   - Drag files onto the drop zone, or
   - Click the drop zone to browse and select files
   - Wait for processing to complete

2. **View Uploaded Documents**
   - Documents appear in a list below the upload area
   - Shows filename, size, and character count
   - Document count badge appears in the header

3. **Ask Questions**
   - Type your question in the chat input
   - The AI will automatically use all uploaded documents as context
   - Documents remain attached until you remove them

4. **Remove Documents**
   - Click the ✕ button on any document to remove it
   - Removed documents will not be used in future queries

### Programmatic Usage

```javascript
// Upload a document
const formData = new FormData();
formData.append('file', fileInput.files[0]);

const response = await fetch('/api/document/upload', {
  method: 'POST',
  body: formData
});

const document = await response.json();

// Use in chat
const chatResponse = await fetch('/api/chat/stream', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    message: 'Summarize this document',
    documentIds: [document.id]
  })
});
```

## Technical Details

### Document Processing Pipeline

1. **Upload** - File received via multipart form data
2. **Validation** - Check file type and size
3. **Text Extraction** - Parse document based on type:
   - PDF: Using PdfPig library
   - DOCX: Using DocumentFormat.OpenXml
   - XLSX: Using DocumentFormat.OpenXml (includes all sheets)
4. **Storage** - Store document metadata and extracted text
5. **Context Injection** - When used in chat, document text is prepended to system message

### NuGet Packages Required

```xml
<PackageReference Include="DocumentFormat.OpenXml" Version="3.0.2" />
<PackageReference Include="PdfPig" Version="0.1.9" />
```

### Storage

Documents are currently stored in-memory using `ConcurrentDictionary`. For production use, consider:
- Database storage (SQL Server, PostgreSQL, MongoDB)
- Blob storage for files (Azure Blob Storage, AWS S3)
- Vector database for semantic search (Pinecone, Weaviate)

### Context Window Considerations

- Perplexity models have a 128k token context window
- Large documents may exceed this limit
- Consider implementing:
  - Document chunking
  - Semantic search over chunks
  - Summary generation for large documents

## File Size Limits

- **Current Limit:** 10MB per file
- **Configurable in:** `DocumentController.cs` (MaxFileSize constant)
- **IIS/Kestrel Limit:** May need adjustment for larger files

## Security Considerations

⚠️ **Important Security Notes:**

1. **File Validation**
   - Only validated MIME types are accepted
   - File content is parsed, not executed
   - Malformed files are rejected

2. **Size Limits**
   - Prevents memory exhaustion attacks
   - Configurable per environment needs

3. **Production Recommendations**
   - Implement user authentication
   - Add rate limiting on uploads
   - Virus scanning for uploaded files
   - Storage quotas per user
   - Audit logging

4. **Data Privacy**
   - Documents stored in memory (lost on restart)
   - No persistence by default
   - Consider encryption for sensitive documents

## Troubleshooting

### Upload Fails
- Check file size (< 10MB)
- Verify file format (PDF, DOCX, XLSX only)
- Ensure modern Office formats (.docx, .xlsx not .doc, .xls)

### Text Not Extracted
- PDF may contain only images (OCR not supported)
- Document may be password-protected
- Check server logs for parsing errors

### Documents Not Used in Chat
- Verify document IDs are being sent in request
- Check server logs for context injection
- Ensure documents weren't removed

### Out of Memory
- Too many/large documents uploaded
- Implement document cleanup/expiration
- Use persistent storage instead of in-memory

## Future Enhancements

Potential improvements:
- [ ] OCR support for scanned documents
- [ ] Document preview/viewer
- [ ] Semantic search across documents
- [ ] Document versioning
- [ ] Shared document collections
- [ ] Export chat with document references
- [ ] Support for more formats (TXT, RTF, HTML)
- [ ] Document summarization on upload
- [ ] Citation tracking in responses
