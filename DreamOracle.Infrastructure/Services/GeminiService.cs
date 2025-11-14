using DreamOracle.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace DreamOracle.Infrastructure.Services
{
    public class GeminiService : IOpenAIService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

      
        public GeminiService(string apiKey, HttpClient httpClient)
        {
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            _httpClient = httpClient;
        }

      
        public GeminiService(IConfiguration config, HttpClient httpClient)
        {
            _apiKey = config["Gemini:ApiKey"]
                   ?? throw new ArgumentNullException("Gemini:ApiKey");
            _httpClient = httpClient;
        }

        public async Task<string> GetChatCompletionAsync(string prompt)
        {
          
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = 500,
                    topP = 0.8,
                    topK = 40
                }
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}",
                    requestBody);

                if (response.IsSuccessStatusCode)
                {
                    // ... giữ nguyên parsing code
                    var jsonResponse = await response.Content.ReadFromJsonAsync<JsonElement>();

                    if (jsonResponse.TryGetProperty("candidates", out var candidates) &&
                        candidates.ValueKind == JsonValueKind.Array &&
                        candidates.GetArrayLength() > 0)
                    {
                        var candidate = candidates[0];
                        if (candidate.TryGetProperty("content", out var content) &&
                            content.TryGetProperty("parts", out var parts) &&
                            parts.ValueKind == JsonValueKind.Array &&
                            parts.GetArrayLength() > 0)
                        {
                            var firstPart = parts[0];
                            if (firstPart.TryGetProperty("text", out var text))
                            {
                                return text.GetString() ?? string.Empty;
                            }
                        }
                    }
                    return "Không thể phân tích phản hồi từ Gemini.";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Gemini API call failed: {response.StatusCode}. {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new HttpRequestException($"Gemini API error: {ex.Message}");
            }
        }
    }
}