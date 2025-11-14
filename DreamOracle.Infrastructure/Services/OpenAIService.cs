//using DreamOracle.Domain.Interfaces;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Net.Http.Json;
//using System.Text;
//using System.Threading.Tasks;

//namespace DreamOracle.Infrastructure.Services
//{
//    public class OpenAIService : IOpenAIService
//    {
//        private readonly HttpClient _httpClient;
//        private readonly string _apiKey;
//        private readonly string _model;
//        private readonly int _maxTokens;
//        private readonly ILogger<OpenAIService> _logger;

//        public OpenAIService(
//            HttpClient httpClient,
//            IConfiguration config,
//            ILogger<OpenAIService> logger)
//        {
//            _httpClient = httpClient;
//            _apiKey = config["OpenAI:ApiKey"] ?? throw new ArgumentNullException("OpenAI:ApiKey");
//            _model = config["OpenAI:Model"] ?? "gpt-3.5-turbo";
//            _maxTokens = int.Parse(config["OpenAI:MaxTokens"] ?? "500");
//            _logger = logger;

//            _httpClient.DefaultRequestHeaders.Authorization =
//                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);
//        }

//        public async Task<string> GetChatCompletionAsync(string prompt)
//        {
//            var requestBody = new
//            {
//                model = _model,
//                messages = new[]
//                {
//                    new { role = "user", content = prompt }
//                },
//                max_tokens = _maxTokens
//            };

//            int maxRetries = 3;
//            int delayMs = 1000;

//            for (int i = 0; i < maxRetries; i++)
//            {
//                try
//                {
//                    var response = await _httpClient.PostAsJsonAsync(
//                        "https://api.openai.com/v1/chat/completions",
//                        requestBody);

//                    if (response.IsSuccessStatusCode)
//                    {
//                        var result = await response.Content.ReadFromJsonAsync<OpenAIResponse>();
//                        return result?.choices[0].message.content ?? string.Empty;
//                    }

//                    if (response.StatusCode == HttpStatusCode.TooManyRequests)
//                    {
//                        // Check for Retry-After header
//                        if (response.Headers.TryGetValues("Retry-After", out var values))
//                        {
//                            if (int.TryParse(values.First(), out int retryAfter))
//                            {
//                                delayMs = retryAfter * 1000;
//                            }
//                        }

//                        if (i < maxRetries - 1)
//                        {
//                            _logger.LogWarning(
//                                "Rate limit hit. Retrying after {Delay}ms (attempt {Attempt}/{Max})",
//                                delayMs, i + 1, maxRetries);

//                            await Task.Delay(delayMs);
//                            delayMs *= 2; // Exponential backoff
//                            continue;
//                        }

//                        var errorContent = await response.Content.ReadAsStringAsync();
//                        _logger.LogError(
//                            "Rate limit exceeded after {Retries} retries. Response: {Error}",
//                            maxRetries, errorContent);

//                        throw new HttpRequestException(
//                            $"OpenAI API rate limit exceeded. Please try again later. " +
//                            $"Error: {response.StatusCode}");
//                    }

//                    // Handle other error status codes
//                    var error = await response.Content.ReadAsStringAsync();
//                    _logger.LogError(
//                        "OpenAI API call failed with status {Status}: {Error}",
//                        response.StatusCode, error);

//                    throw new HttpRequestException(
//                        $"OpenAI API call failed: {response.StatusCode}. Details: {error}");
//                }
//                catch (HttpRequestException)
//                {
//                    throw; // Re-throw HTTP exceptions
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Unexpected error calling OpenAI API");
//                    throw new HttpRequestException($"Unexpected error: {ex.Message}", ex);
//                }
//            }

//            throw new HttpRequestException("Max retries exceeded for OpenAI API call");
//        }
//    }

//    public class OpenAIResponse
//    {
//        public Choice[] choices { get; set; } = Array.Empty<Choice>();
//    }

//    public class Choice
//    {
//        public Message message { get; set; } = new();
//    }

//    public class Message
//    {
//        public string content { get; set; } = string.Empty;
//    }
//}