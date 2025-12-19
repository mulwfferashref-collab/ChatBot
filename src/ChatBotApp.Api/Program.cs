using ChatBotApp.Api.Configuration;
using ChatBotApp.Api.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<OpenAIConfiguration>(builder.Configuration.GetSection("OpenAI"));

builder.Services.AddHttpClient<IOpenAIService, OpenAIService>((serviceProvider, client) =>
{
    var config = serviceProvider.GetRequiredService<IOptions<OpenAIConfiguration>>().Value;
    client.BaseAddress = new Uri(config.BaseUrl);
    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.ApiKey}");
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorServer", policy =>
    {
        policy.WithOrigins(
                  "https://localhost:5002",
                  "https://localhost:5002",
                  "https://localhost:7002")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddLogging();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowBlazorServer");
app.UseAuthorization();
app.MapControllers();

app.Run();

