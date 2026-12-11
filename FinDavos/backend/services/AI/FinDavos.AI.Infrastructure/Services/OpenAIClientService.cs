using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FinDavos.AI.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace FinDavos.AI.Infrastructure.Services;

public sealed class OpenAIClientService(
    HttpClient httpClient,
    IConfiguration configuration) : IOpenAIClientService
{
    public async Task<(string Content, int TokensUsed)> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var apiKey = configuration["OpenAI:ApiKey"] ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("OpenAI API key is not configured.");
        }

        var model = configuration["OpenAI:Model"] ?? "gpt-4o-mini";
        using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        req.Content = JsonContent.Create(new
        {
            model,
            temperature = 0.2,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            }
        });

        using var res = await httpClient.SendAsync(req, cancellationToken);
        res.EnsureSuccessStatusCode();

        using var doc = await JsonDocument.ParseAsync(await res.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var content = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        var tokens = doc.RootElement.TryGetProperty("usage", out var usage)
                     && usage.TryGetProperty("total_tokens", out var total)
            ? total.GetInt32()
            : 0;

        return (content, tokens);
    }
}
