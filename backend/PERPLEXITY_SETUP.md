# Perplexity API Integration Setup

## Overview
The Chat Prompt API has been integrated with Perplexity AI to provide real-time AI-powered responses.

## Configuration

### 1. Get Your Perplexity API Key
1. Go to [Perplexity API](https://www.perplexity.ai/)
2. Sign up or log in to your account
3. Navigate to the API settings
4. Generate a new API key

### 2. Configure the Application

#### Development Environment
Update `appsettings.Development.json` with your API key:

```json
{
  "Perplexity": {
    "ApiKey": "pplx-your-actual-api-key-here",
    "ApiUrl": "https://api.perplexity.ai/chat/completions",
    "Model": "llama-3.1-sonar-small-128k-online"
  }
}
```

#### Production Environment
For production, set the API key using environment variables or a secure configuration provider:

```bash
export Perplexity__ApiKey="pplx-your-actual-api-key-here"
```

Or use User Secrets for development:
```bash
cd backend/ChatPromptApi
dotnet user-secrets set "Perplexity:ApiKey" "pplx-your-actual-api-key-here"
```

### 3. Available Models
You can change the default model in the configuration or select it from the UI. Available models include:
- `llama-3.1-sonar-small-128k-online` (default, fast and cost-effective)
- `llama-3.1-sonar-large-128k-online` (more powerful)
- `llama-3.1-sonar-huge-128k-online` (most capable)

The UI includes a model selector that allows users to choose which model to use for each conversation.

### 4. Run the Application

```bash
cd backend/ChatPromptApi
dotnet run
```

The API will be available at `http://localhost:5000`

## API Endpoint

### POST `/api/chat/stream`

**Request Body:**
```json
{
  "message": "Your question here",
  "model": "llama-3.1-sonar-small-128k-online"
}
```

**Note:** The `model` field is optional. If not provided, it will use the default model from configuration.

**Response:**
- Streams text response in real-time
- Content-Type: `text/plain; charset=utf-8`

## Features
- ✅ Real-time streaming responses
- ✅ Perplexity AI integration
- ✅ Dynamic model selection from UI
- ✅ Three AI model tiers to choose from
- ✅ Automatic retry with exponential backoff (3 attempts)
- ✅ Error handling and logging
- ✅ Configurable default model
- ✅ CORS enabled for frontend

## Security Notes
- ⚠️ Never commit API keys to version control
- ⚠️ Use environment variables or secure vaults in production
- ⚠️ The `appsettings.json` contains a placeholder - replace it with your actual key
- ⚠️ Consider adding rate limiting for production use

## Troubleshooting

### API Key Issues
If you see authentication errors:
1. Verify your API key is correctly set
2. Check that the key hasn't expired
3. Ensure proper formatting (should start with `pplx-`)

### Retry Behavior
The service automatically retries failed requests up to 3 times with exponential backoff:
- **Attempt 1**: Immediate
- **Attempt 2**: After 2 second delay
- **Attempt 3**: After 4 second delay

Retries occur for:
- Network errors (connection failures, timeouts)
- Server errors (HTTP 5xx)
- Rate limiting (HTTP 429)

Client errors (HTTP 4xx except 429) are not retried as they indicate invalid requests.

### Streaming Issues
If streaming doesn't work:
1. Check your firewall settings
2. Verify CORS configuration
3. Check browser console for errors
