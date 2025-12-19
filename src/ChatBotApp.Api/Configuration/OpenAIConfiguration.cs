namespace ChatBotApp.Api.Configuration;

public class OpenAIConfiguration
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-3.5-turbo";
}


