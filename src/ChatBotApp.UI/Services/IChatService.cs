using ChatBotApp.UI.Models;

namespace ChatBotApp.UI.Services;

public interface IChatService
{
    Task<ChatResponse> SendMessageAsync(List<MessageDto> messages);
}

public class ChatResponse
{
    public string Message { get; set; } = string.Empty;
}


