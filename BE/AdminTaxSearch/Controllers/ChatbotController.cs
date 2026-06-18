using AdminTaxSearch.Models.DTOs;
using AdminTaxSearch.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace AdminTaxSearch.Controllers
{
    [ApiController]
    [Route("api/chatbot")]
    public class ChatbotController : ControllerBase
    {
        private readonly ChatbotService _chatbotService;
        private readonly TaxService _taxService;

        public ChatbotController(ChatbotService chatbotService, TaxService taxService)
        {
            _chatbotService = chatbotService;
            _taxService = taxService;
        }

        [HttpPost("ask")]
        public async Task<ChatResponse> Ask([FromBody] ChatRequest request)
        {
            string msg = request.Message.Trim();

            // LOGIC NHẬN DIỆN THÔNG MINH HƠN

            // 1. Nếu là chuỗi số (MST/CCCD) -> Tra cứu ngay
            if (Regex.IsMatch(msg, @"\d{9,}"))
            {
                // Extract số từ chuỗi (ví dụ: "Tra cứu 123456789")
                var match = Regex.Match(msg, @"\d{9,13}");
                if (match.Success)
                {
                    var taxInfo = await _taxService.LookupTaxAsync(match.Value);
                    return new ChatResponse { Answer = taxInfo };
                }
            }

            // 2. Nếu có từ khóa "tra cứu" + tên/số -> Tra cứu
            if (msg.StartsWith("tra cứu", StringComparison.OrdinalIgnoreCase) ||
                msg.StartsWith("tìm", StringComparison.OrdinalIgnoreCase))
            {
                string query = msg.Replace("tra cứu", "", StringComparison.OrdinalIgnoreCase)
                                  .Replace("tìm", "", StringComparison.OrdinalIgnoreCase)
                                  .Trim();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    // Check hành chính trước
                    var adminInfo = await _chatbotService.LookupAdministrativeAsync(query);
                    if (adminInfo != null)
                    {
                        return new ChatResponse { Answer = adminInfo };
                    }

                    var taxInfo = await _taxService.LookupTaxAsync(query);
                    return new ChatResponse { Answer = taxInfo };
                }
            }

            // 3. Kiểm tra câu hỏi về thay đổi hành chính (WardMapping)
            // Các từ khóa: "hành chính", "tên mới", "đổi tên", "sáp nhập", "lên phường", "lên quận"
            // HOẶC chứa các từ khóa địa danh: "phường", "xã", "quận", "huyện", "thành phố", "tỉnh"
            string[] adminKeywords = { "hành chính", "tên mới", "đổi tên", "sáp nhập", "lên phường", "lên quận", "là gì" };
            string[] locationKeywords = { "phường ", "xã ", "thị trấn ", "quận ", "huyện ", "thành phố ", "thị xã ", "tỉnh ", "tp ", "tp. " };
            
            bool isAdminQuery = adminKeywords.Any(k => msg.Contains(k, StringComparison.OrdinalIgnoreCase));
            bool isLocationQuery = locationKeywords.Any(k => msg.ToLower().Contains(k));

            if (isAdminQuery || isLocationQuery)
            {
                var adminInfo = await _chatbotService.LookupAdministrativeAsync(msg);
                if (!string.IsNullOrEmpty(adminInfo))
                {
                    return new ChatResponse { Answer = adminInfo };
                }
                
                // Nếu có từ khóa hành chính/địa danh nhưng không tìm thấy -> Trả về thông báo luôn, KHÔNG gọi AI
                // (Tránh trường hợp AI bị lỗi 500 hoặc trả lời linh tinh)
                if (isAdminQuery || isLocationQuery)
                {
                     return new ChatResponse { Answer = "Không tìm thấy thông tin thay đổi hành chính cho địa danh này. Vui lòng kiểm tra chính tả (có dấu) và thử lại." };
                }
            }

            // 4. Các trường hợp còn lại (Hỏi đáp chung) -> Gọi AI (đã có Cache)
            var answer = await _chatbotService.AskOllamaAsync(msg);
            return new ChatResponse { Answer = answer };
        }
    }
}
