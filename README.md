# ChatBot Application

A production-ready chatbot application built with ASP.NET Core Web API and Blazor Server, integrated with OpenAI Chat Completions API.

## Architecture

### Backend (API)
- **ASP.NET Core Web API** (.NET 8)
- Clean Architecture with SOLID principles
- Layered structure: Controllers → Services → Interfaces → DTOs → Configuration
- HttpClient for OpenAI integration
- Dependency Injection
- Comprehensive logging and exception handling

### Frontend (UI)
- **Blazor Server** application
- Chat-style UI with bubble design
- Real-time communication with API
- Session-based chat history

## Project Structure

```
ChatBotApp/
├── src/
│   ├── ChatBotApp.Api/          # Web API project
│   │   ├── Controllers/         # ChatController
│   │   ├── Services/            # IOpenAIService, OpenAIService
│   │   ├── DTOs/                # ChatRequest, ChatResponse, MessageDto
│   │   ├── Configuration/       # OpenAIConfiguration
│   │   └── Program.cs
│   │
│   └── ChatBotApp.UI/           # Blazor Server project
│       ├── Pages/               # Chat.razor
│       ├── Services/            # IChatService, ChatService
│       ├── Models/              # ChatMessage, MessageDto
│       ├── wwwroot/
│       │   ├── css/            # site.css
│       │   └── js/             # site.js
│       └── Program.cs
│
└── ChatBotApp.sln
```

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- OpenAI API Key

### Configuration

1. **API Configuration** (`src/ChatBotApp.Api/appsettings.json`):
   ```json
   {
     "OpenAI": {
       "ApiKey": "your-openai-api-key-here",
       "BaseUrl": "https://api.openai.com/v1",
       "Model": "gpt-3.5-turbo"
     }
   }
   ```

2. **UI Configuration** (`src/ChatBotApp.UI/appsettings.json`):
   ```json
   {
     "ApiBaseUrl": "https://localhost:7001"
   }
   ```

### Running the Application

1. **Restore packages and build**:
   ```bash
   dotnet restore
   dotnet build
   ```

2. **Run the API** (Terminal 1):
   ```bash
   cd src/ChatBotApp.Api
   dotnet run
   ```
   API will be available at: `https://localhost:7001`

3. **Run the UI** (Terminal 2):
   ```bash
   cd src/ChatBotApp.UI
   dotnet run
   ```
   UI will be available at: `https://localhost:7002`

4. **Access the application**:
   Open your browser and navigate to `https://localhost:7002`

## Backend Flow

1. **Request Flow**:
   - Client sends POST request to `/api/chat` with message history
   - `ChatController` receives request and validates it
   - `ChatController` calls `IOpenAIService.GetChatCompletionAsync()`
   - `OpenAIService` uses `HttpClient` to call OpenAI API
   - Response is parsed and only assistant message is extracted
   - `ChatResponse` is returned to client

2. **Key Components**:
   - **ChatController**: Handles HTTP requests, validation, error handling
   - **IOpenAIService/OpenAIService**: Encapsulates OpenAI API communication
   - **DTOs**: Data transfer objects for request/response
   - **OpenAIConfiguration**: Configuration model for OpenAI settings

## Frontend Flow

1. **User Interaction**:
   - User types message and clicks Send or presses Enter
   - Message is added to chat history (user role)
   - Loading indicator is shown

2. **API Communication**:
   - `ChatService` sends HTTP POST to API with all messages
   - API processes request and returns assistant response
   - Response is added to chat history (assistant role)

3. **UI Updates**:
   - Chat bubbles render based on message role
   - Auto-scroll to latest message
   - Loading indicator removed

4. **Key Components**:
   - **Chat.razor**: Main chat page component
   - **IChatService/ChatService**: Handles API communication
   - **ChatMessage**: Model for UI chat messages
   - **CSS**: Styling for chat bubbles and layout

## Features

- ✅ Clean Architecture with SOLID principles
- ✅ Dependency Injection throughout
- ✅ Comprehensive error handling and logging
- ✅ Chat bubble UI (user right, bot left)
- ✅ Enter key to send messages
- ✅ Loading indicators
- ✅ Auto-scroll to latest message
- ✅ Session-based chat history
- ✅ CORS configuration for API access
- ✅ Swagger UI for API testing (Development)

## API Endpoints

### POST /api/chat
Sends chat messages to OpenAI and returns assistant response.

**Request Body**:
```json
{
  "messages": [
    {
      "role": "user",
      "content": "Hello, how are you?"
    }
  ]
}
```

**Response**:
```json
{
  "message": "Hello! I'm doing well, thank you for asking..."
}
```

## Notes

- Chat history is maintained in Blazor Server session (in-memory)
- No authentication or database included
- API key should be kept secure (consider using User Secrets or Azure Key Vault in production)
- CORS is configured to allow Blazor Server origins


