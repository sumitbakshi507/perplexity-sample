# Model Selection Feature

## Overview
The application now includes a dynamic model selector that allows users to choose between different Perplexity AI models in real-time.

## Frontend Changes

### New Components
- **ModelSelector.tsx**: Dropdown component for selecting AI models
- **ModelSelector.css**: Styling for the model selector

### Updated Components
- **ChatInterface.tsx**: Added model state management and passes selected model to API
- **InputBox.tsx**: Integrated ModelSelector component
- **types.ts**: Added model types and constants

### Available Models
1. **Sonar Small** (`llama-3.1-sonar-small-128k-online`)
   - Fast and cost-effective
   - Best for quick responses
   
2. **Sonar Large** (`llama-3.1-sonar-large-128k-online`)
   - More powerful responses
   - Better for complex queries
   
3. **Sonar Huge** (`llama-3.1-sonar-huge-128k-online`)
   - Most capable model
   - Best quality responses

## Backend Changes

### Updated Files
- **ChatRequest.cs**: Added optional `Model` property
- **IPerplexityService.cs**: Added optional `model` parameter
- **PerplexityService.cs**: Accepts model parameter, falls back to config default
- **ChatController.cs**: Passes model from request to service

### API Behavior
- If a model is specified in the request, it will be used
- If no model is specified, the default from `appsettings.json` is used
- This allows both UI-driven and configuration-driven model selection

## Usage

### From the UI
1. Open the chat interface
2. Select your preferred model from the dropdown at the bottom
3. Send your message
4. The selected model will be used for that conversation

### From the API
```bash
curl -X POST http://localhost:5000/api/chat/stream \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Hello",
    "model": "llama-3.1-sonar-large-128k-online"
  }'
```

## Implementation Details

### State Management
- Model selection is stored in React state
- Default model is "llama-3.1-sonar-small-128k-online"
- Model can be changed at any time, even during ongoing conversations

### API Integration
- Model is sent as part of the request body
- Backend validates and uses the specified model
- Logging includes which model is being used for each request

### User Experience
- Model selector is disabled during streaming to prevent mid-stream changes
- Clean dropdown interface with model descriptions
- Responsive design matches existing UI style
