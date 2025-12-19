using ChatBotApp.Api.DTOs;
using ChatBotApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IOpenAIService openAIService, ILogger<ChatController> logger)
    {
        _openAIService = openAIService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Post([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (request == null || request.Messages == null || !request.Messages.Any())
            {
                return BadRequest(new ChatResponse { Message = "Messages cannot be empty." });
            }

            _logger.LogInformation("Received chat request with {Count} messages", request.Messages.Count);

            var assistantMessage = await _openAIService.GetChatCompletionAsync(request.Messages, cancellationToken);

            return Ok(new ChatResponse { Message = assistantMessage });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            return StatusCode(500, new ChatResponse { Message = "An error occurred while processing your request. Please try again." });
        }
    }
}


