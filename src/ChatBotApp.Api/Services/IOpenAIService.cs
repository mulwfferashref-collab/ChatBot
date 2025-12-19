using ChatBotApp.Api.DTOs;

namespace ChatBotApp.Api.Services;

public interface IOpenAIService
{
    Task<string> GetChatCompletionAsync(List<MessageDto> messages, CancellationToken cancellationToken = default);
}


