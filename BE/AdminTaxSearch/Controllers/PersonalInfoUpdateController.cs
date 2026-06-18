using AdminTaxSearch.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminTaxSearch.Controllers
{
    [ApiController]
    [Route("api/personal-info-update")]
    public class PersonalInfoUpdateController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PersonalInfoUpdateController(AppDbContext context)
        {
            _context = context;
        }

        // User gửi yêu cầu cập nhật PersonalInfo
        [HttpPost("request")]
        [Authorize] // Bắt buộc đăng nhập
        public async Task<IActionResult> RequestUpdate([FromBody] PersonalInfoUpdateRequestDto req)
        {
            // Lấy userId từ JWT
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "uid");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized(new { error = "Không thể xác thực người dùng" });

            // Tìm PersonalInfo theo TaxId hoặc Idnumber
            var person = await _context.PersonalInfos
                .FirstOrDefaultAsync(p => p.TaxId == req.TaxId || p.Idnumber == req.TaxId);

            if (person == null)
                return NotFound(new { error = "Không tìm thấy thông tin cá nhân với mã số này" });

            try
            {
                // Cập nhật các trường nếu có giá trị
                if (!string.IsNullOrWhiteSpace(req.PhoneNumber))
                    person.PhoneNumber = req.PhoneNumber;

                if (!string.IsNullOrWhiteSpace(req.Email))
                    person.Email = req.Email;

                if (!string.IsNullOrWhiteSpace(req.HouseNumber))
                    person.HouseNumber = req.HouseNumber;

                if (!string.IsNullOrWhiteSpace(req.Street))
                    person.Street = req.Street;

                if (!string.IsNullOrWhiteSpace(req.Ward))
                    person.Ward = req.Ward;

                if (!string.IsNullOrWhiteSpace(req.District))
                    person.District = req.District;

                if (!string.IsNullOrWhiteSpace(req.Province))
                    person.Province = req.Province;

                if (!string.IsNullOrWhiteSpace(req.Occupation))
                    person.Occupation = req.Occupation;

                if (req.DateOfBirth.HasValue)
                    person.DateOfBirth = req.DateOfBirth;

                // ĐẶT TRẠNG THÁI PENDING - Chờ admin duyệt
                person.Status = "Pending";
                person.RequestedByUserId = userId;
                person.UpdateDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Yêu cầu cập nhật đã được gửi và đang chờ duyệt." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi khi gửi yêu cầu: " + ex.Message });
            }
        }
    }

    // DTO cho yêu cầu cập nhật
    public class PersonalInfoUpdateRequestDto
    {
        public string TaxId { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? HouseNumber { get; set; }
        public string? Street { get; set; }
        public string? Ward { get; set; }
        public string? District { get; set; }
        public string? Province { get; set; }
        public string? Occupation { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
