using AdminTaxSearch.Models.DTOs;
using HtmlAgilityPack;
using System.Net.Http;
using System.Web;
using System.Xml;

namespace AdminTaxSearch.Services
{
    public interface IFastScrapeService
    {
        Task<TaxInfo?> ScrapeAsync(string taxIdOrCccd);
    }

    public class FastScrapeService : IFastScrapeService
    {
        private readonly HttpClient _http;
        private readonly ILogger<FastScrapeService> _logger;

        public FastScrapeService(HttpClient http, ILogger<FastScrapeService> logger)
        {
            _http = http;
            _logger = logger;

            // Configure HttpClient
            _http.Timeout = TimeSpan.FromSeconds(30);
            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            _http.DefaultRequestHeaders.Add("Accept",
                "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8");
            _http.DefaultRequestHeaders.Add("Accept-Language", "vi-VN,vi;q=0.9,en-US;q=0.8,en;q=0.7");
            _http.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
        }

        public async Task<TaxInfo?> ScrapeAsync(string taxIdOrCccd)
        {
            try
            {
                _logger.LogInformation($"FastScrape: Starting scrape for {taxIdOrCccd}");

                // Bước 1: Gửi request tìm kiếm
                var searchUrl = $"https://masothue.com/?q={HttpUtility.UrlEncode(taxIdOrCccd)}&search=1";
                _logger.LogDebug($"FastScrape: Requesting {searchUrl}");
                await Task.Delay(Random.Shared.Next(1000, 2000));  // Delay 1-2 giây

                var response = await _http.GetAsync(searchUrl);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"FastScrape: HTTP {response.StatusCode} for {taxIdOrCccd}");
                    return null;
                }

                var html = await response.Content.ReadAsStringAsync();

                // Bước 2: Parse HTML với HtmlAgilityPack
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                // Extract thông tin chính
                var name = GetTextByXPath(doc, "//table[@class='table-taxinfo']//th//span[@class='copy']");
                var taxId = GetTextByXPath(doc, "//td[@itemprop='taxID']//span[@class='copy']");
                var status = GetTextByXPath(doc, "//*[@id='tax-status-html']");

                if (string.IsNullOrEmpty(taxId) && string.IsNullOrEmpty(name))
                {
                    _logger.LogWarning($"FastScrape: No data found for {taxIdOrCccd}");
                    return null;
                }

                // Extract thông tin từ bảng
                string? representative = null;
                string? address = null;
                string? type = null;
                DateOnly? dob = null;
                DateOnly? founding = null;

                var rows = doc.DocumentNode.SelectNodes("//table[@class='table-taxinfo']//tr");
                if (rows != null)
                {
                    foreach (var row in rows)
                    {
                        var cells = row.SelectNodes(".//td");
                        if (cells == null || cells.Count < 2) continue;

                        var label = HtmlEntity.DeEntitize(cells[0].InnerText).Trim();
                        var value = HtmlEntity.DeEntitize(cells[1].InnerText).Trim();

                        if (string.IsNullOrEmpty(value)) continue;

                        // Người đại diện
                        if (label.Contains("Người đại diện") || label.Contains("Người nộp"))
                        {
                            representative = value;
                        }
                        // Địa chỉ
                        else if (label.Contains("Địa chỉ"))
                        {
                            address = value;
                        }
                        // Loại hình
                        else if (label.Contains("Loại hình") || label.Contains("Type"))
                        {
                            type = value;
                        }
                        // Ngày sinh / Ngày thành lập
                        else if (label.Contains("Ngày"))
                        {
                            if (DateTime.TryParse(value, out var dt))
                            {
                                if (label.Contains("sinh"))
                                    dob = DateOnly.FromDateTime(dt);
                                else if (label.Contains("hoạt động") || label.Contains("cấp") || label.Contains("thành lập"))
                                    founding = DateOnly.FromDateTime(dt);
                            }
                        }
                    }
                }

                // Nếu chưa có địa chỉ, lấy từ meta description
                if (string.IsNullOrEmpty(address))
                {
                    var meta = doc.DocumentNode.SelectSingleNode("//meta[@name='description']");
                    var content = meta?.GetAttributeValue("content", "");
                    if (!string.IsNullOrEmpty(content))
                    {
                        var parts = content.Split(" - ");
                        if (parts.Length > 1)
                        {
                            address = parts[^1].Trim();
                        }
                    }
                }

                // Xác định loại: Cá nhân hay Doanh nghiệp
                bool isPersonal = DetermineIfPersonal(taxId, type);

                var result = new TaxInfo
                {
                    TaxId = taxId ?? taxIdOrCccd,
                    Name = name ?? "",
                    Representative = representative,
                    Address = address,
                    Status = status,
                    DateOfBirth = isPersonal ? dob : null,
                    FoundingDate = !isPersonal ? founding : null,
                    Type = isPersonal ? "Personal" : "Business"
                };

                _logger.LogInformation($"FastScrape: Successfully scraped {taxIdOrCccd} - Type: {result.Type}");
                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, $"FastScrape: HTTP error for {taxIdOrCccd}");
                return null;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, $"FastScrape: Timeout for {taxIdOrCccd}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"FastScrape: Unexpected error for {taxIdOrCccd}");
                return null;
            }
        }


        private string? GetTextByXPath(HtmlDocument doc, string xpath)
        {
            try
            {
                var node = doc.DocumentNode.SelectSingleNode(xpath);
                if (node == null) return null;
                // ✅ FIX: Sử dụng WebUtility.HtmlDecode thay vì HtmlEntity.DeEntitize
                var text = System.Net.WebUtility.HtmlDecode(node.InnerText).Trim();
                return string.IsNullOrEmpty(text) ? null : text;
            }
            catch
            {
                return null;
            }
        }

        private bool DetermineIfPersonal(string? taxId, string? type)
        {
            // 1. Ưu tiên check loại hình từ web scrape
            if (!string.IsNullOrWhiteSpace(type))
            {
                if (type.Contains("Cá nhân", StringComparison.OrdinalIgnoreCase)) return true;
                if (type.Contains("Doanh nghiệp", StringComparison.OrdinalIgnoreCase) || 
                    type.Contains("Công ty", StringComparison.OrdinalIgnoreCase)) return false;
            }

            // 2. Check format MST
            if (!string.IsNullOrEmpty(taxId))
            {
                // MST cá nhân thường là 10 số (nếu là hộ KD) hoặc CCCD (12 số)
                // MST doanh nghiệp con/chi nhánh có dấu "-" (ví dụ 0101234567-001) -> Chắc chắn là Business
                if (taxId.Contains("-")) return false;
            }

            // 3. Mặc định: Nếu không có dấu hiệu rõ ràng của Business -> Coi là Personal
            // (Vì user report đang bị lưu nhầm Personal thành Business)
            return true;
        }
    }
}
