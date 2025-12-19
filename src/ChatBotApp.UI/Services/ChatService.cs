using System.Net.Http.Json;
using ChatBotApp.UI.Models;

namespace ChatBotApp.UI.Services;

public class ChatService : IChatService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ChatService> _logger;

    public ChatService(HttpClient httpClient, ILogger<ChatService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ChatResponse> SendMessageAsync(List<MessageDto> messages)
    {
        try
        {
            var request = new ChatRequest
            {
                Messages = messages
            };

            var response = await _httpClient.PostAsJsonAsync("api/chat", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
            return result ?? new ChatResponse { Message = "No response received." };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error occurred while calling chat API");
            throw new Exception("Failed to communicate with the chat service. Please ensure the API is running.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to chat API");
            throw;
        }
    }
}

public class ChatRequest
{
    public List<MessageDto> Messages { get; set; } = new();
}


