using AdminTaxSearch.Data;
using AdminTaxSearch.Models.DTOs;
using AdminTaxSearch.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

namespace AdminTaxSearch.Controllers
{
    /// <summary>
    /// API công khai cho phép tra cứu qua URL đơn giản
    /// Không cần header, API key nằm trực tiếp trong URL
    /// </summary>
    [ApiController]
    [Route("api")]
    public class PublicLookupController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILookupService _lookupService;

        public PublicLookupController(AppDbContext db, ILookupService lookupService)
        {
            _db = db;
            _lookupService = lookupService;
        }

        /// <summary>
        /// Tra cứu cá nhân theo CCCD
        /// URL: GET /api/{apikey}/cccd/{cccdNumber}
        /// Ví dụ: GET /api/abc123xyz/cccd/001234567890
        /// </summary>
        [HttpGet("{apikey}/cccd/{cccdNumber}")]
        public async Task<IActionResult> LookupByCCCD(string apikey, string cccdNumber)
        {
            // 1. Validate API Key
            var validationResult = await ValidateApiKey(apikey);
            if (validationResult != null)
                return validationResult;

            // 2. Validate CCCD format
            if (string.IsNullOrEmpty(cccdNumber) || cccdNumber.Length != 12)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "CCCD phải có đúng 12 số",
                    example = "Ví dụ: /api/your-api-key/cccd/001234567890"
                });
            }

            // 3. Tra cứu thông tin
            var result = await _lookupService.LookupPersonAsync(new PersonLookupDto
            {
                IdNumber = cccdNumber
            });

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = $"Không tìm thấy thông tin với CCCD: {cccdNumber}"
                });
            }

            // 4. Trả về kết quả
            return Ok(new
            {
                success = true,
                message = "Tra cứu thành công",
                data = result,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Tra cứu cá nhân theo MST
        /// URL: GET /api/{apikey}/mst/{mstNumber}
        /// Ví dụ: GET /api/abc123xyz/mst/0123456789
        /// </summary>
        [HttpGet("{apikey}/mst/{mstNumber}")]
        public async Task<IActionResult> LookupByMST(string apikey, string mstNumber)
        {
            // 1. Validate API Key
            var validationResult = await ValidateApiKey(apikey);
            if (validationResult != null)
                return validationResult;

            // 2. Validate MST format
            if (string.IsNullOrEmpty(mstNumber) || mstNumber.Length < 10)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "MST phải có ít nhất 10 ký tự",
                    example = "Ví dụ: /api/your-api-key/mst/0123456789"
                });
            }

            // 3. Tra cứu thông tin
            var result = await _lookupService.LookupPersonAsync(new PersonLookupDto
            {
                TaxId = mstNumber
            });

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = $"Không tìm thấy thông tin với MST: {mstNumber}"
                });
            }

            // 4. Trả về kết quả
            return Ok(new
            {
                success = true,
                message = "Tra cứu thành công",
                data = result,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Tra cứu doanh nghiệp theo MST
        /// URL: GET /api/{apikey}/business/{mstNumber}
        /// Ví dụ: GET /api/abc123xyz/business/0123456789-001
        /// </summary>
        [HttpGet("{apikey}/business/{mstNumber}")]
        public async Task<IActionResult> LookupBusiness(string apikey, string mstNumber)
        {
            // 1. Validate API Key
            var validationResult = await ValidateApiKey(apikey);
            if (validationResult != null)
                return validationResult;

            // 2. Validate MST format
            if (string.IsNullOrEmpty(mstNumber))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Vui lòng cung cấp MST doanh nghiệp",
                    example = "Ví dụ: /api/your-api-key/business/0123456789-001"
                });
            }

            // 3. Tra cứu thông tin
            var result = await _lookupService.LookupBusinessAsync(new BusinessLookupDto
            {
                TaxId = mstNumber
            });

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = $"Không tìm thấy doanh nghiệp với MST: {mstNumber}"
                });
            }

            // 4. Trả về kết quả
            return Ok(new
            {
                success = true,
                message = "Tra cứu thành công",
                data = result,
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Validate API Key và cập nhật thống kê
        /// </summary>
        private async Task<IActionResult?> ValidateApiKey(string apikey)
        {
            if (string.IsNullOrEmpty(apikey))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "API Key không được cung cấp",
                    help = "URL phải có dạng: /api/{your-api-key}/cccd/{number}"
                });
            }

            // Tìm API key trong database
            var apikeyRecord = await _db.Apikeys
                .FirstOrDefaultAsync(a => a.Apikey1 == apikey && a.IsActive == true);

            if (apikeyRecord == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "API Key không hợp lệ hoặc đã bị vô hiệu hóa",
                    help = "Vui lòng kiểm tra lại API Key hoặc liên hệ quản trị viên"
                });
            }

            // Cập nhật thống kê sử dụng
            apikeyRecord.RequestCount = (apikeyRecord.RequestCount ?? 0) + 1;
            apikeyRecord.LastUsedDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return null; // Không có lỗi
        }
    }
}