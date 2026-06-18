using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace AdminTaxSearch.Services
{
    public class ChatbotService
    {
        private readonly HttpClient _http;
        private readonly IMemoryCache _cache;
        private readonly Data.AppDbContext _context;

        public ChatbotService(HttpClient http, IMemoryCache cache, Data.AppDbContext context)
        {
            _http = http;
            _cache = cache;
            _context = context;
        }

        public async Task<string> AskOllamaAsync(string prompt)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(prompt))
                    return "Vui lòng nhập nội dung câu hỏi của bạn.";

                string cacheKey = $"chat_{prompt.Trim().ToLower()}";
                if (_cache.TryGetValue(cacheKey, out string? cachedAnswer) && cachedAnswer != null)
                {
                    return cachedAnswer;
                }
                // System prompt chi tiết hơn cho chatbot chuyên nghiệp
                string systemPrompt = @"Bạn là trợ lý ảo thông minh của Hệ thống Tra cứu Thông tin Hành chính & Thuế.

NHIỆM VỤ CỦA BẠN:
- Hỗ trợ người dân và doanh nghiệp tra cứu thông tin hành chính, thuế và pháp lý
- Tư vấn về các thủ tục, quy định liên quan đến thuế, mã số thuế, CCCD
- Giải đáp thắc mắc về thay đổi địa danh hành chính (sáp nhập, đổi tên phường/xã/huyện/tỉnh)
- Hướng dẫn sử dụng các tính năng của hệ thống

PHONG CÁCH TRẢ LỜI:
- Chuyên nghiệp, chính xác, dễ hiểu
- Ngắn gọn nhưng đầy đủ thông tin
- Thân thiện và hữu ích
- Sử dụng tiếng Việt có dấu chuẩn

LƯU Ý:
- Nếu không chắc chắn, hãy gợi ý người dùng nhập chính xác hơn
- Đề xuất các tính năng hệ thống có thể giúp người dùng
- Không đưa ra thông tin pháp lý chắc chắn 100% nếu chưa tra cứu trong database";

                var request = new
                {
                    model = "qwen2:1.5b",
                    prompt = prompt,
                    stream = false,
                    system = systemPrompt,
                    options = new
                    {
                        temperature = 0.7,
                        num_predict = 800,  // Tăng lên để trả lời chi tiết hơn
                        top_k = 40,
                        top_p = 0.9,
                        repeat_penalty = 1.1  // Tránh lặp lại
                    }
                };

                _http.Timeout = TimeSpan.FromSeconds(60);

                var response = await _http.PostAsJsonAsync(
                    "http://localhost:11434/api/generate",
                    request
                );

                if (!response.IsSuccessStatusCode)
                {
                    return "⚠️ Hệ thống AI đang tạm thời bận. Vui lòng thử lại sau hoặc liên hệ bộ phận hỗ trợ.";
                }

                using var jsonDoc = await JsonDocument.ParseAsync(
                    await response.Content.ReadAsStreamAsync()
                );

                string aiReply = "Xin lỗi, tôi chưa hiểu rõ câu hỏi của bạn. Bạn có thể diễn đạt chi tiết hơn được không?";
                if (jsonDoc.RootElement.TryGetProperty("response", out var responseProp))
                {
                    aiReply = responseProp.GetString()?.Trim() ?? aiReply;
                }

                // Cache kết quả tốt
                if (!string.IsNullOrWhiteSpace(aiReply) && !aiReply.Contains("lỗi") && !aiReply.Contains("⚠️"))
                {
                    _cache.Set(cacheKey, aiReply, TimeSpan.FromMinutes(30));
                }

                return aiReply;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Chatbot Error: {ex.Message}");
                return "⚠️ Đang có sự cố kết nối với hệ thống AI. Vui lòng thử lại sau ít phút.";
            }
        }

        public async Task<string?> LookupAdministrativeAsync(string query)
        {
            // 1. Pre-process: Loại bỏ các từ khóa hỏi đáp
            string cleanQuery = query.ToLower()
                .Replace("hành chính mới là gì", "")
                .Replace("hành chính mới", "")
                .Replace("tên mới là gì", "")
                .Replace("đổi tên thành gì", "")
                .Replace("là gì", "")
                .Replace("cho biết", "")
                .Replace("tra cứu", "")
                .Trim();

            // 2. Tách chuỗi thông minh (có dấu phẩy hoặc không)
            string ward = "", district = "", province = "";

            // Chuẩn hóa chuỗi để dễ xử lý (thêm khoảng trắng quanh dấu phẩy)
            string processQuery = cleanQuery.Replace(",", " , ");

            // Logic tách đơn giản: Nếu có dấu phẩy, dùng dấu phẩy. Nếu không, cố gắng đoán.
            if (cleanQuery.Contains(","))
            {
                var parts = cleanQuery.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                ward = parts.Length >= 1 ? parts[0] : "";
                district = parts.Length >= 2 ? parts[1] : "";
                province = parts.Length >= 3 ? parts[2] : "";
            }
            else
            {
                // Cố gắng tách dựa trên từ khóa địa danh
                int provinceIndex = -1;
                string[] provinceKeys = { "tỉnh ", "thành phố ", "tp ", "tp. " };
                foreach (var key in provinceKeys)
                {
                    int idx = processQuery.LastIndexOf(key);
                    if (idx > 0)
                    {
                        provinceIndex = idx;
                        break;
                    }
                }

                if (provinceIndex != -1)
                {
                    province = processQuery.Substring(provinceIndex).Trim();
                    string leftPart = processQuery.Substring(0, provinceIndex).Trim();

                    int districtIndex = -1;
                    string[] districtKeys = { "quận ", "huyện ", "thị xã ", "tx ", "tx. ", "thành phố ", "q ", "q. ", "h ", "h. " };
                    foreach (var key in districtKeys)
                    {
                        int idx = leftPart.LastIndexOf(key);
                        if (idx >= 0)
                        {
                            districtIndex = idx;
                            break;
                        }
                    }

                    if (districtIndex != -1)
                    {
                        district = leftPart.Substring(districtIndex).Trim();
                        ward = leftPart.Substring(0, districtIndex).Trim();
                    }
                    else
                    {
                        string[] wardKeys = { "phường ", "xã ", "thị trấn ", "p ", "p. ", "x ", "x. ", "tt ", "tt. " };
                        bool isWard = wardKeys.Any(k => leftPart.ToLower().StartsWith(k));

                        if (isWard)
                        {
                            ward = leftPart;
                            district = "";
                        }
                        else
                        {
                            var subParts = leftPart.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (subParts.Length >= 2) district = leftPart;
                            else ward = leftPart;
                        }
                    }
                }
                else
                {
                    int districtIndex = -1;
                    string[] districtKeys = { "quận ", "huyện ", "thị xã ", "tx ", "tx. ", "q ", "q. ", "h ", "h. " };
                    foreach (var key in districtKeys)
                    {
                        int idx = processQuery.LastIndexOf(key);
                        if (idx >= 0)
                        {
                            districtIndex = idx;
                            break;
                        }
                    }

                    if (districtIndex != -1)
                    {
                        district = processQuery.Substring(districtIndex).Trim();
                        ward = processQuery.Substring(0, districtIndex).Trim();
                    }
                    else
                    {
                        ward = processQuery;
                    }
                }
            }

            // Helper functions
            string CleanPrefix(string s)
            {
                if (string.IsNullOrEmpty(s)) return "";
                s = s.ToLower();
                string[] prefixes = {
                    "phường ", "xã ", "thị trấn ",
                    "quận ", "huyện ", "thành phố ", "thị xã ", "tỉnh ",
                    "tp ", "tp. ", "tx ", "tx. ",
                    "q ", "q. ", "p ", "p. ", "tt ", "tt. ", "h ", "h. ", "x ", "x. "
                };
                foreach (var p in prefixes)
                {
                    if (s.StartsWith(p))
                    {
                        s = s.Substring(p.Length).Trim();
                        break;
                    }
                }
                return s;
            }

            string RemoveAccents(string text)
            {
                if (string.IsNullOrEmpty(text)) return text;
                string[] arr1 = new string[] { "á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ",
                "đ",
                "é", "è", "ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ",
                "í", "ì", "ỉ", "ĩ", "ị",
                "ó", "ò", "ỏ", "õ", "ọ", "ô", "ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ", "ợ",
                "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử", "ữ", "ự",
                "ý", "ỳ", "ỷ", "ỹ", "ỵ"};
                string[] arr2 = new string[] { "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
                "d",
                "e", "e", "e", "e", "e", "e", "e", "e", "e", "e", "e",
                "i", "i", "i", "i", "i",
                "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o",
                "u", "u", "u", "u", "u", "u", "u", "u", "u", "u", "u",
                "y", "y", "y", "y", "y"};
                for (int i = 0; i < arr1.Length; i++)
                {
                    text = text.Replace(arr1[i], arr2[i]);
                    text = text.Replace(arr1[i].ToUpper(), arr2[i].ToUpper());
                }
                return text;
            }

            string coreWard = RemoveAccents(CleanPrefix(ward));
            string coreDistrict = RemoveAccents(CleanPrefix(district));
            string coreProvince = RemoveAccents(CleanPrefix(province));

            if (string.IsNullOrEmpty(coreWard)) return null;

            var candidates = await _context.WardMappings
                .Where(w => w.OldWardName.Contains(ward) || w.OldWardName.Contains(coreWard))
                .Take(50)
                .ToListAsync();

            var match = candidates.FirstOrDefault(w =>
            {
                string dbWard = RemoveAccents(w.OldWardName.ToLower());
                string dbDistrict = RemoveAccents(w.OldDistrictName.ToLower());
                string dbProvince = RemoveAccents(w.OldProvinceName.ToLower());

                bool wardMatch = dbWard.Contains(coreWard);
                bool districtMatch = string.IsNullOrEmpty(coreDistrict) || dbDistrict.Contains(coreDistrict);
                bool provinceMatch = string.IsNullOrEmpty(coreProvince) || dbProvince.Contains(coreProvince);

                if (!provinceMatch && string.IsNullOrEmpty(coreDistrict))
                {
                    if (dbDistrict.Contains(coreProvince))
                    {
                        provinceMatch = true;
                    }
                }

                return wardMatch && districtMatch && provinceMatch;
            });

            if (match != null)
            {
                return $"📍 THÔNG TIN THAY ĐỔI ĐƠN VỊ HÀNH CHÍNH\n\n" +
                       $"🔹 Tên đơn vị cũ:\n" +
                       $"   • Phường/Xã: {match.OldWardName}\n" +
                       $"   • Quận/Huyện: {match.OldDistrictName}\n" +
                       $"   • Tỉnh/TP: {match.OldProvinceName}\n\n" +
                       $"🔸 Tên đơn vị mới:\n" +
                       $"   • Phường/Xã: {match.NewWardName}\n" +
                       $"   • Tỉnh/TP: {match.NewProvinceName}\n" +
                       $"   • Mã đơn vị mới: {match.NewWardCode}\n\n" +
                       $"ℹ️ Thông tin này được cập nhật từ cơ sở dữ liệu chính thức về thay đổi đơn vị hành chính.";
            }

            return null;
        }
    }
}