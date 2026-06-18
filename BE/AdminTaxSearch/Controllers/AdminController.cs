using AdminTaxSearch.Data;
using AdminTaxSearch.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminTaxSearch.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("personal-info")]
        public async Task<IActionResult> GetPersonalInfo()
        {
            var data = await _context.PersonalInfos
                .AsNoTracking()
                .OrderByDescending(p => p.UpdateDate)
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("business-info")]
        public async Task<IActionResult> GetBusinessInfo()
        {
            var data = await _context.BusinessInfos
                .AsNoTracking()
                .ToListAsync();
            return Ok(data);
        }

        // API mới: Admin cập nhật trực tiếp PersonalInfo
        [HttpPut("personal-info/{personId}")]
        public async Task<IActionResult> UpdatePersonalInfo(int personId, [FromBody] PersonalInfoUpdateDto data)
        {
            var person = await _context.PersonalInfos.FindAsync(personId);
            if (person == null) 
                return NotFound(new { error = "Không tìm thấy thông tin cá nhân" });

            try
            {
                // Cập nhật các trường nếu có giá trị
                if (!string.IsNullOrWhiteSpace(data.FullName))
                    person.FullName = data.FullName;

                if (!string.IsNullOrWhiteSpace(data.PhoneNumber))
                    person.PhoneNumber = data.PhoneNumber;

                if (!string.IsNullOrWhiteSpace(data.Email))
                    person.Email = data.Email;

                if (!string.IsNullOrWhiteSpace(data.HouseNumber))
                    person.HouseNumber = data.HouseNumber;

                if (!string.IsNullOrWhiteSpace(data.Street))
                    person.Street = data.Street;

                if (!string.IsNullOrWhiteSpace(data.Ward))
                    person.Ward = data.Ward;

                if (!string.IsNullOrWhiteSpace(data.District))
                    person.District = data.District;

                if (!string.IsNullOrWhiteSpace(data.Province))
                    person.Province = data.Province;

                if (!string.IsNullOrWhiteSpace(data.Address))
                    person.Address = data.Address;

                if (!string.IsNullOrWhiteSpace(data.Occupation))
                    person.Occupation = data.Occupation;

                if (data.DateOfBirth.HasValue)
                    person.DateOfBirth = data.DateOfBirth;

                // Cập nhật UserId nếu được chỉ định (admin có thể gán ownership)
                if (data.UserId.HasValue)
                    person.UserId = data.UserId;

                person.UpdateDate = DateTime.Now;
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Cập nhật thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi khi cập nhật: " + ex.Message });
            }
        }

        // Lấy danh sách PersonalInfo có Status = "Pending" (chờ duyệt)
        [HttpGet("personal-info/pending")]
        public async Task<IActionResult> GetPendingPersonalInfo()
        {
            var data = await _context.PersonalInfos
                .Where(p => p.Status == "Pending")
                .OrderByDescending(p => p.UpdateDate)
                .ToListAsync();
            return Ok(data);
        }

        // Admin duyệt yêu cầu cập nhật
        [HttpPost("personal-info/{personId}/approve")]
        public async Task<IActionResult> ApprovePersonalInfo(int personId)
        {
            var person = await _context.PersonalInfos.FindAsync(personId);
            if (person == null)
                return NotFound(new { error = "Không tìm thấy thông tin" });

            if (person.Status != "Pending")
                return BadRequest(new { error = "Yêu cầu không ở trạng thái chờ duyệt" });

            try
            {
                // Duyệt: Chuyển ownership cho user đã gửi yêu cầu
                person.Status = "Approved";
                person.UserId = person.RequestedByUserId; // Gán ownership
                person.UpdateDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Đã duyệt thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi khi duyệt: " + ex.Message });
            }
        }

        // Admin từ chối yêu cầu
        [HttpPost("personal-info/{personId}/reject")]
        public async Task<IActionResult> RejectPersonalInfo(int personId)
        {
            var person = await _context.PersonalInfos.FindAsync(personId);
            if (person == null)
                return NotFound(new { error = "Không tìm thấy thông tin" });

            if (person.Status != "Pending")
                return BadRequest(new { error = "Yêu cầu không ở trạng thái chờ duyệt" });

            person.Status = "Rejected";
            person.UpdateDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Đã từ chối yêu cầu" });
        }
    }

    // DTO cho việc cập nhật PersonalInfo
    public class PersonalInfoUpdateDto
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? HouseNumber { get; set; }
        public string? Street { get; set; }
        public string? Ward { get; set; }
        public string? District { get; set; }
        public string? Province { get; set; }
        public string? Address { get; set; }
        public string? Occupation { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public int? UserId { get; set; } // Admin có thể gán ownership
    }
}
