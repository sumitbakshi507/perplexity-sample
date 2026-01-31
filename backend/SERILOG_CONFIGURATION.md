# Serilog Configuration

## Overview
The application uses Serilog for structured logging with console and file outputs.

## Features

### Logging Outputs
- **Console**: Formatted console output with timestamp, level, and context
- **File**: Rolling daily log files stored in `logs/` directory

### Log Levels
- **Production**: Information and above
- **Development**: Debug and above

### Enrichment
- **MachineName**: Logs the machine name for distributed systems
- **ThreadId**: Includes thread ID for concurrency tracking
- **LogContext**: Supports structured logging with properties

### Request Logging
Automatic HTTP request logging with:
- Request path and method
- Response status code
- Response time
- Client IP (if available)

## Configuration

### Production (appsettings.json)
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.AspNetCore": "Warning"
      }
    }
  }
}
```

### Development (appsettings.Development.json)
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft": "Information"
      }
    }
  }
}
```

## Log Files

### Location
Logs are stored in the `logs/` directory:
- **Production**: `logs/chatprompt-YYYYMMDD.log`
- **Development**: `logs/chatprompt-dev-YYYYMMDD.log`

### Retention
- **Production**: 7 days
- **Development**: 3 days

### Format
```
2026-01-31 12:34:56.789 +00:00 [INF] ChatPromptApi.Controllers.ChatController: Received message: Hello
```

## Usage in Code

### Basic Logging
```csharp
_logger.LogInformation("Processing document: {FileName}", fileName);
_logger.LogWarning("Retry attempt {Attempt} of {MaxRetries}", attempt, maxRetries);
_logger.LogError(exception, "Error processing request");
```

### Structured Logging
```csharp
_logger.LogInformation(
    "Document uploaded: {FileName} (ID: {DocumentId}, Size: {FileSize})",
    document.FileName,
    document.Id,
    document.FileSize);
```

### Log Scopes
```csharp
using (_logger.BeginScope("DocumentId: {DocumentId}", documentId))
{
    _logger.LogInformation("Processing document");
    // All logs in this scope will include DocumentId
}
```

## Benefits

### Structured Logging
- Easy to query and filter logs
- Properties are typed and searchable
- Better for log aggregation tools

### Performance
- Asynchronous writing
- Batching for file writes
- Minimal performance impact

### Diagnostics
- Thread ID helps identify concurrency issues
- Request logging tracks API performance
- Machine name useful in distributed systems

## Integration with Tools

Serilog can integrate with:
- **Seq**: Local log server with UI
- **Elasticsearch**: Log aggregation and search
- **Application Insights**: Azure monitoring
- **Datadog**: Cloud monitoring
- **Splunk**: Enterprise log management

To add additional sinks, install the relevant NuGet packages and update configuration.

## Best Practices

### Do's ✅
- Use structured logging with properties
- Log at appropriate levels (Debug, Info, Warning, Error, Fatal)
- Include context in error logs
- Use meaningful message templates

### Don'ts ❌
- Don't log sensitive data (passwords, API keys, PII)
- Don't log in tight loops (use sampling)
- Don't use string interpolation in log messages
- Don't catch and log without context

## Example Outputs

### Console (Development)
```
[12:34:56 INF] ChatPromptApi.Controllers.ChatController: Received message: Hello
[12:34:56 DBG] ChatPromptApi.Services.PerplexityService: Sending request to Perplexity API: llama-3.1-sonar-small-128k-online
[12:34:57 INF] ChatPromptApi.Services.PerplexityService: Perplexity API call succeeded on attempt 1
```

### File
```
2026-01-31 12:34:56.123 +00:00 [INF] ChatPromptApi.Controllers.ChatController: Received message: Hello
2026-01-31 12:34:56.234 +00:00 [DBG] ChatPromptApi.Services.PerplexityService: Sending request to Perplexity API: llama-3.1-sonar-small-128k-online
2026-01-31 12:34:57.345 +00:00 [INF] ChatPromptApi.Services.PerplexityService: Perplexity API call succeeded on attempt 1
```

## Troubleshooting

### No Logs Appearing
1. Check `logs/` directory exists and is writable
2. Verify Serilog configuration in appsettings.json
3. Ensure log level allows the messages you expect

### Log Files Too Large
1. Reduce retention period
2. Increase minimum log level
3. Add filtering for noisy components

### Performance Issues
1. Check file system performance
2. Consider using async sinks
3. Reduce log volume in hot paths
