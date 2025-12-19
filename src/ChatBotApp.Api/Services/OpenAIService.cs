using System.Net.Http.Json;
using System.Text.Json;
using ChatBotApp.Api.Configuration;
using ChatBotApp.Api.DTOs;
using Microsoft.Extensions.Options;

namespace ChatBotApp.Api.Services;

public class OpenAIService : IOpenAIService
{
    private readonly HttpClient _httpClient;
    private readonly OpenAIConfiguration _configuration;
    private readonly ILogger<OpenAIService> _logger;

    public OpenAIService(
        HttpClient httpClient,
        IOptions<OpenAIConfiguration> configuration,
        ILogger<OpenAIService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration.Value;
        _logger = logger;
    }

    public async Task<string> GetChatCompletionAsync(List<MessageDto> messages, CancellationToken cancellationToken = default)
    {
        try
        {
            var requestBody = new
            {
                model = _configuration.Model,
                messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray()
            };

            _logger.LogInformation("Sending request to OpenAI API with model: {Model}", _configuration.Model);

            var response = await _httpClient.PostAsJsonAsync("chat/completions", requestBody, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var jsonDocument = JsonDocument.Parse(responseContent);

            var assistantMessage = jsonDocument.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(assistantMessage))
            {
                _logger.LogWarning("Received empty response from OpenAI API");
                return "I apologize, but I didn't receive a valid response.";
            }

            _logger.LogInformation("Successfully received response from OpenAI API");
            return assistantMessage;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error occurred while calling OpenAI API");
            throw new Exception("Failed to communicate with OpenAI service. Please check your API key and network connection.", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON parsing error occurred while processing OpenAI response");
            throw new Exception("Failed to parse response from OpenAI service.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while calling OpenAI API");
            throw;
        }
    }
}

