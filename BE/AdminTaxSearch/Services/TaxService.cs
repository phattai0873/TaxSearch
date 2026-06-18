using AdminTaxSearch.Data;
using AdminTaxSearch.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace AdminTaxSearch.Services
{
    public class TaxService
    {
        private readonly AppDbContext _context;
        private readonly IFastScrapeService _fastScrape;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TaxService(AppDbContext context, IFastScrapeService fastScrape, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _fastScrape = fastScrape;
            _httpContextAccessor = httpContextAccessor;
        }

        // Helper to get current user ID from JWT
        private int? GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == "uid");
            
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                return userId;
            
            return null;
        }

        public async Task<string> LookupTaxAsync(string query)
        {
            // Clean query
            query = query.Trim();

            // 1. Tìm trong DB Cá nhân
            var person = await _context.PersonalInfos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.TaxId == query || p.Idnumber == query || p.FullName.Contains(query));

            if (person != null)
                return FormatPersonalInfo(person, "DATABASE");

            // 2. Tìm trong DB Doanh nghiệp
            var company = await _context.BusinessInfos
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.TaxId == query || c.BusinessName.Contains(query));

            if (company != null)
                return FormatBusinessInfo(company, "DATABASE");

            // 3. Nếu là Mã số thuế hoặc CCCD (số) -> Dùng FastScrape (2-3s)
            if (Regex.IsMatch(query, @"^\d{9,14}$"))
            {
                // FIX: ScrapeAsync trả về TaxInfo, KHÔNG PHẢI ScrapeSearchResultDto
                var taxInfo = await _fastScrape.ScrapeAsync(query);

                if (taxInfo != null)
                {
                    return FormatTaxInfo(taxInfo);
                }
            }

            // 4. Không tìm thấy
            return FormatNotFound(query);
        }

        // ============ FORMAT METHODS ============

        private string FormatPersonalInfo(dynamic person, string source)
        {
            var result = $"👤 THÔNG TIN CÁ NHÂN\n" +
                         $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n";

            result += $"📊 Nguồn: {(source == "DATABASE" ? "Cơ sở dữ liệu nội bộ" : "Tra cứu trực tuyến")}\n\n";

            result += $"📋 Thông tin cơ bản:\n";
            result += $"   • Họ và tên: {person.FullName}\n";

            if (!string.IsNullOrEmpty(person.TaxId))
                result += $"   • Mã số thuế (MST): {person.TaxId}\n";

            if (!string.IsNullOrEmpty(person.Idnumber))
                result += $"   • Số CCCD/CMND: {person.Idnumber}\n";

            try
            {
                if (person.DateOfBirth != null)
                    result += $"   • Ngày sinh: {person.DateOfBirth:dd/MM/yyyy}\n";
            }
            catch { }

            result += "\n";

            if (!string.IsNullOrEmpty(person.Address))
            {
                result += $"📍 Địa chỉ:\n" +
                         $"   {person.Address}\n\n";
            }

            try
            {
                if (!string.IsNullOrEmpty(person.PhoneNumber) || !string.IsNullOrEmpty(person.Email))
                {
                    result += $"📞 Thông tin liên hệ:\n";

                    if (!string.IsNullOrEmpty(person.PhoneNumber))
                        result += $"   • Điện thoại: {person.PhoneNumber}\n";

                    if (!string.IsNullOrEmpty(person.Email))
                        result += $"   • Email: {person.Email}\n";

                    result += "\n";
                }
            }
            catch { }

            result += $"💰 Thông tin thuế:\n";
            result += $"   • Loại đối tượng: Cá nhân\n";
            result += $"   • Trạng thái MST: {(string.IsNullOrEmpty(person.TaxId) ? "Chưa đăng ký" : "Đã đăng ký")}\n";

            try
            {
                if (!string.IsNullOrEmpty(person.Status))
                    result += $"   • Tình trạng: {person.Status}\n";
            }
            catch { }

            result += "\n";
            result += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            result += $"ℹ️  Thông tin được tra cứu từ {(source == "DATABASE" ? "cơ sở dữ liệu chính thức" : "hệ thống trực tuyến")}\n";
            result += $"📅 Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n";
            result += $"💡 Lưu ý: Vui lòng kiểm tra kỹ thông tin trước khi sử dụng cho mục đích pháp lý";

            return result;
        }

        private string FormatBusinessInfo(dynamic company, string source)
        {
            var result = $"🏢 THÔNG TIN DOANH NGHIỆP\n" +
                         $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n";

            result += $"📊 Nguồn: {(source == "DATABASE" ? "Cơ sở dữ liệu nội bộ" : "Tra cứu trực tuyến")}\n\n";

            result += $"📋 Thông tin doanh nghiệp:\n";
            result += $"   • Tên doanh nghiệp: {company.BusinessName}\n";

            if (!string.IsNullOrEmpty(company.TaxId))
                result += $"   • Mã số thuế: {company.TaxId}\n";

            try
            {
                if (!string.IsNullOrEmpty(company.BusinessType))
                    result += $"   • Loại hình: {company.BusinessType}\n";
            }
            catch { }

            try
            {
                if (company.EstablishmentDate != null)
                    result += $"   • Ngày thành lập: {company.EstablishmentDate:dd/MM/yyyy}\n";
            }
            catch { }

            result += "\n";

            if (!string.IsNullOrEmpty(company.Address))
            {
                result += $"📍 Địa chỉ trụ sở:\n" +
                         $"   {company.Address}\n\n";
            }

            try
            {
                if (!string.IsNullOrEmpty(company.Representative))
                {
                    result += $"👤 Người đại diện pháp luật:\n";
                    result += $"   • Họ và tên: {company.Representative}\n";

                    if (!string.IsNullOrEmpty(company.RepresentativePosition))
                        result += $"   • Chức vụ: {company.RepresentativePosition}\n";

                    result += "\n";
                }
            }
            catch { }

            try
            {
                if (!string.IsNullOrEmpty(company.PhoneNumber) ||
                    !string.IsNullOrEmpty(company.Email) ||
                    !string.IsNullOrEmpty(company.Website))
                {
                    result += $"📞 Thông tin liên hệ:\n";

                    if (!string.IsNullOrEmpty(company.PhoneNumber))
                        result += $"   • Điện thoại: {company.PhoneNumber}\n";

                    if (!string.IsNullOrEmpty(company.Email))
                        result += $"   • Email: {company.Email}\n";

                    if (!string.IsNullOrEmpty(company.Website))
                        result += $"   • Website: {company.Website}\n";

                    result += "\n";
                }
            }
            catch { }

            try
            {
                if (!string.IsNullOrEmpty(company.BusinessField) || company.Capital != null)
                {
                    result += $"💼 Thông tin kinh doanh:\n";

                    if (!string.IsNullOrEmpty(company.BusinessField))
                        result += $"   • Ngành nghề: {company.BusinessField}\n";

                    if (company.Capital != null && company.Capital > 0)
                        result += $"   • Vốn điều lệ: {company.Capital:N0} VNĐ\n";
                }
            }
            catch { }

            result += $"💰 Thông tin thuế & trạng thái:\n";
            result += $"   • Loại đối tượng: Doanh nghiệp\n";

            if (!string.IsNullOrEmpty(company.Status))
            {
                string statusIcon = company.Status.Contains("Đang hoạt động") ||
                                   company.Status.Contains("Hoạt động") ? "🟢" : "🔴";
                result += $"   • Trạng thái: {statusIcon} {company.Status}\n";
            }

            result += "\n";
            result += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            result += $"ℹ️  Thông tin được tra cứu từ {(source == "DATABASE" ? "cơ sở dữ liệu doanh nghiệp" : "hệ thống trực tuyến")}\n";
            result += $"📅 Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n";
            result += $"💡 Lưu ý: Thông tin có thể thay đổi, vui lòng kiểm tra lại tại cơ quan thuế";

            return result;
        }

        private string FormatTaxInfo(TaxInfo taxInfo)
        {
            // Xác định loại (Cá nhân hay Doanh nghiệp)
            string icon = "📄";
            string title = "THÔNG TIN TRA CỨU";

            // Kiểm tra các properties có tồn tại không
            try
            {
                if (!string.IsNullOrEmpty(taxInfo.Type))
                {
                    bool isPersonal = taxInfo.Type.ToLower() == "personal";
                    icon = isPersonal ? "👤" : "🏢";
                    title = isPersonal ? "THÔNG TIN CÁ NHÂN" : "THÔNG TIN DOANH NGHIỆP";
                }
            }
            catch { }

            var result = $"{icon} {title}\n" +
                         $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n";

            result += $"📊 Nguồn: Tra cứu trực tuyến (FastScrape)\n\n";

            result += $"📋 Thông tin cơ bản:\n";

            // Name
            try
            {
                if (!string.IsNullOrEmpty(taxInfo.Name))
                    result += $"   • Tên: {taxInfo.Name}\n";
            }
            catch { }

            // TaxId
            try
            {
                if (!string.IsNullOrEmpty(taxInfo.TaxId))
                    result += $"   • Mã số thuế: {taxInfo.TaxId}\n";
            }
            catch { }

            result += "\n";

            // Address
            try
            {
                if (!string.IsNullOrEmpty(taxInfo.Address))
                {
                    result += $"📍 Địa chỉ:\n" +
                             $"   {taxInfo.Address}\n\n";
                }
            }
            catch { }

            // Status
            try
            {
                if (!string.IsNullOrEmpty(taxInfo.Status))
                {
                    result += $"💰 Trạng thái:\n";
                    string statusIcon = taxInfo.Status.Contains("Hoạt động") ||
                                       taxInfo.Status.Contains("Active") ? "🟢" : "🔴";
                    result += $"   • {statusIcon} {taxInfo.Status}\n\n";
                }
            }
            catch { }

            result += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            result += $"ℹ️  Thông tin được tra cứu từ hệ thống trực tuyến\n";
            result += $"📅 Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n";
            result += $"⚡ Dữ liệu realtime - có thể chưa được lưu vào database\n";
            result += $"💡 Để có thông tin chính xác nhất, vui lòng liên hệ cơ quan thuế";

            return result;
        }

        private string FormatNotFound(string query)
        {
            var result = $"❌ KHÔNG TÌM THẤY THÔNG TIN\n" +
                         $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n";

            result += $"Không tìm thấy thông tin với từ khóa: \"{query}\"\n\n";

            result += $"💡 Gợi ý kiểm tra:\n\n";

            if (Regex.IsMatch(query, @"^\d+$"))
            {
                result += $"📌 Bạn đang tra cứu bằng SỐ:\n";
                result += $"   • Kiểm tra lại độ dài:\n";
                result += $"     - MST cá nhân: 10 số\n";
                result += $"     - MST doanh nghiệp: 10-13 số\n";
                result += $"     - CCCD: 12 số\n";
                result += $"     - CMND: 9 số (cũ)\n\n";
                result += $"   • Đảm bảo nhập đầy đủ, không thiếu số\n";
                result += $"   • Không có khoảng trắng hoặc ký tự đặc biệt\n\n";
            }
            else
            {
                result += $"📌 Bạn đang tra cứu bằng TÊN:\n";
                result += $"   • Nhập chính xác họ và tên (có dấu)\n";
                result += $"   • Thử tìm bằng mã số thuế hoặc CCCD\n";
                result += $"   • Kiểm tra tên có đúng chính tả không\n\n";
            }

            result += $"🔍 Các cách tra cứu khác:\n";
            result += $"   • Tra cứu cá nhân: Dùng MST hoặc CCCD\n";
            result += $"   • Tra cứu doanh nghiệp: Dùng MST hoặc tên công ty\n";
            result += $"   • Sử dụng chatbot: Gõ \"tra cứu [MST/tên]\"\n\n";

            result += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            result += $"📞 Cần hỗ trợ?\n";
            result += $"   • Liên hệ bộ phận CSKH: 1900-xxxx\n";
            result += $"   • Email: support@taxsearch.vn\n";
            result += $"   • Hoặc sử dụng chatbot để được tư vấn chi tiết\n\n";
            result += $"⏰ Thời gian hỗ trợ: 8:00 - 17:00 (T2-T6)";

            return result;
        }
    }
}