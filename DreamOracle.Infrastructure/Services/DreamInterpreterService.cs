using DreamOracle.Domain.Entities;
using DreamOracle.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DreamOracle.Infrastructure.Services
{
    public class DreamInterpreterService : IDreamInterpreter
    {
        private readonly IOpenAIService _openAIService;
        public DreamInterpreterService(IOpenAIService openAIService)
        {
            _openAIService = openAIService;
        }

        public async Task<InterpretationResult> InterpretDreamAsync(string description)
        {
            var prompt = CreateDreamPrompt(description);
            var aiResponse = await _openAIService.GetChatCompletionAsync(prompt);

            return ParseAIResponse(aiResponse, "dream");
        }

        public async Task<InterpretationResult> InterpretEventAsync(string description)
        {
           var prompt = CreateEventPrompt(description);
            var aiResponse = await _openAIService.GetChatCompletionAsync(prompt);
            return ParseAIResponse(aiResponse, "event");
        }
        private string CreateDreamPrompt(string dream)
        {
            return $$"""
    Bạn là chuyên gia giải mã giấc mơ và sự kiện. Hãy phân tích giấc mơ hoặc sự kiện: "{{dream}}"
    và trả lời theo JSON format với:
    - "interpretation": Giải thích ý nghĩa chi tiết (3-4 câu)
    - "luckyNumbers": 3 số may mắn từ 10-99 
    - "response": Lời khuyên và giải thích tại sao chọn các số này (3-4 câu)
    
    PHÂN TÍCH THEO VĂN HÓA VIỆT NAM VÀ GIẢI THÍCH RÕ LÝ DO CHỌN CÁC CON SỐ.
    
    Ví dụ output:
    {
        "interpretation": "Giấc mơ hoặc sự kiện này cho thấy...",
        "luckyNumbers": ["23", "45", "67"],
        "response": "Bạn nên... Các con số 23, 45, 67 được chọn vì..."
    }
    """;
        }
        private string CreateEventPrompt(string eventDesc)
        {
            return $$"""
    Bạn là chuyên gia phân tích sự kiện và dự đoán tương lai. Hãy phân tích sự kiện: "{{eventDesc}}"
    
    YÊU CẦU QUAN TRỌNG:
    1. PHÂN TÍCH Ý NGHĨA: Giải thích ý nghĩa và tác động của sự kiện này
    2. ĐƯA RA DỰ ĐOÁN: Dự đoán kết quả và đưa ra lời khuyên
    3. CON SỐ MAY MẮN: Đưa ra 3 con số may mắn từ 10-99 và GIẢI THÍCH lý do chọn
    
    TRẢ LỜI THEO FORMAT JSON CHÍNH XÁC:
    {
        "interpretation": "PHẦN NÀY HÃY PHÂN TÍCH Ý NGHĨA SỰ KIỆN THẬT CHI TIẾT - đừng fix cứng",
        "luckyNumbers": ["XX", "YY", "ZZ"],
        "response": "PHẦN NÀY HÃY ĐƯA RA DỰ ĐOÁN, LỜI KHUYÊN VÀ GIẢI THÍCH CÁC CON SỐ - đừng fix cứng"
    }
    
    LƯU Ý:
    - Phân tích dựa trên kinh nghiệm và quan sát
    - Giải thích rõ mối liên hệ giữa sự kiện và các con số
    - Mang tính tích cực và động viên
    """;
        }
        private InterpretationResult ParseAIResponse(string aiResponse, string type)
        {
            try
            {
                

                var cleanResponse = CleanJsonResponse(aiResponse);

              

                var json = JsonDocument.Parse(cleanResponse);

                var interpretation = json.RootElement.GetProperty("interpretation").GetString() ?? "";
                var luckyNumbers = json.RootElement.GetProperty("luckyNumbers").EnumerateArray()
                    .Select(x => x.GetString() ?? "").ToArray();
                var response = json.RootElement.GetProperty("response").GetString() ?? "";

              

                return new InterpretationResult
                {
                    Interpretation = interpretation,
                    LuckyNumbers = luckyNumbers,
                    Response = response,
                    CreatedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
              

                return CreateFallbackResponse(type);
            }
        }

      
        private string CleanJsonResponse(string rawResponse)
        {
            if (string.IsNullOrEmpty(rawResponse))
                return rawResponse;

            var cleaned = rawResponse
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

           
            var startIndex = cleaned.IndexOf('{');
            var endIndex = cleaned.LastIndexOf('}');

            if (startIndex >= 0 && endIndex > startIndex)
            {
                cleaned = cleaned.Substring(startIndex, endIndex - startIndex + 1);
            }

            return cleaned;
        }
        private InterpretationResult CreateFallbackResponse(string type)
        {
            var random = new Random();
            var numbers = Enumerable.Range(0, 3)
                .Select(_ => random.Next(10, 100).ToString())
                .ToArray();

            return type == "dream"
                ? new InterpretationResult
                {
                    Interpretation = "Giấc mơ mang ý nghĩa tích cực về tương lai",
                    LuckyNumbers = numbers,
                    Response = "Giấc mơ của bạn cho thấy những điều tốt đẹp sắp đến. Hãy giữ tinh thần lạc quan!",
                    CreatedAt = DateTime.UtcNow
                }
                : new InterpretationResult
                {
                    Interpretation = "Sự kiện này mang đến cơ hội mới",
                    LuckyNumbers = numbers,
                    Response = "Sự kiện này sẽ mở ra những hướng đi tích cực trong cuộc sống của bạn!",
                    CreatedAt = DateTime.UtcNow
                };
        }
    }
}

