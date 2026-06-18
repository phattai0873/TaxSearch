using AdminTaxSearch.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminTaxSearch.Controllers
{
    [ApiController]
    [Route("api/update")]
    public class UpdateController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UpdateController(AppDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách yêu cầu Pending từ PersonalInfo
        [HttpGet("pending")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var pendingPersons = await _context.PersonalInfos
                .Where(p => p.Status == "Pending")
                .Join(_context.Users,
                    p => p.RequestedByUserId,
                    u => u.UserId,
                    (p, u) => new
                    {
                        id = p.PersonId,
                        taxId = p.TaxId,
                        type = "Personal",
                        content = (object)new
                        {
                            fullName = p.FullName,
                            phoneNumber = p.PhoneNumber,
                            email = p.Email,
                            houseNumber = p.HouseNumber,
                            street = p.Street,
                            ward = p.Ward,
                            district = p.District,
                            province = p.Province,
                            occupation = p.Occupation,
                            dateOfBirth = p.DateOfBirth,
                            address = p.Address
                        },
                        status = p.Status,
                        createdAt = p.UpdateDate,
                        userId = p.RequestedByUserId,
                        userFullName = u.FullName,
                        userDateOfBirth = u.DateOfBirth
                    })
                .ToListAsync();

            var pendingBusinesses = await _context.BusinessInfos
                .Where(b => b.Status == "Pending")
                .Join(_context.Users,
                    b => b.RequestedByUserId,
                    u => u.UserId,
                    (b, u) => new
                    {
                        id = b.BusinessId,
                        taxId = b.TaxId,
                        type = "Business",
                        content = (object)new
                        {
                            fullName = b.BusinessName,
                            representative = b.Representative,
                            businessField = b.BusinessField,
                            headOffice = b.HeadOffice,
                            address = b.Address,
                            foundingDate = b.FoundingDate
                        },
                        status = b.Status,
                        createdAt = b.UpdateDate,
                        userId = b.RequestedByUserId,
                        userFullName = u.FullName,
                        userDateOfBirth = u.DateOfBirth
                    })
                .ToListAsync();

            var allPending = pendingPersons.Concat(pendingBusinesses).OrderByDescending(x => x.createdAt).ToList();
            return Ok(allPending);
        }

        // Duyệt yêu cầu (id là PersonId)
        [HttpPost("approve/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> ApproveRequest(int id, [FromQuery] string type = "Personal")
        {
            if (type == "Business")
            {
                var business = await _context.BusinessInfos.FindAsync(id);
                if (business == null) return NotFound(new { error = "Không tìm thấy thông tin doanh nghiệp" });
                if (business.Status != "Pending") return BadRequest(new { error = "Yêu cầu không ở trạng thái chờ duyệt" });

                business.Status = "Approved";
                business.UserId = business.RequestedByUserId;
                business.UpdateDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Đã duyệt doanh nghiệp thành công" });
            }

            var person = await _context.PersonalInfos.FindAsync(id);
            if (person == null) return NotFound(new { error = "Không tìm thấy thông tin cá nhân" });
            if (person.Status != "Pending") return BadRequest(new { error = "Yêu cầu không ở trạng thái chờ duyệt" });

            try
            {
                person.Status = "Approved";
                person.UserId = person.RequestedByUserId;
                person.UpdateDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Đã duyệt thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi khi duyệt: " + ex.Message });
            }
        }

        // Từ chối yêu cầu (id là PersonId)
        [HttpPost("reject/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> RejectRequest(int id, [FromQuery] string type = "Personal")
        {
            if (type == "Business")
            {
                var business = await _context.BusinessInfos.FindAsync(id);
                if (business == null) return NotFound(new { error = "Không tìm thấy thông tin doanh nghiệp" });
                if (business.Status != "Pending") return BadRequest(new { error = "Yêu cầu không ở trạng thái chờ duyệt" });

                business.Status = "Rejected";
                business.UpdateDate = DateTime.Now;
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Đã từ chối yêu cầu doanh nghiệp" });
            }

            var person = await _context.PersonalInfos.FindAsync(id);
            if (person == null) return NotFound(new { error = "Không tìm thấy thông tin" });
            if (person.Status != "Pending") return BadRequest(new { error = "Yêu cầu không ở trạng thái chờ duyệt" });

            person.Status = "Rejected";
            person.UpdateDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Đã từ chối yêu cầu" });
        }
        // Gửi yêu cầu cập nhật
        [HttpPost("request")]
        [Authorize]
        public async Task<IActionResult> RequestUpdate([FromBody] UpdateRequestDto req)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "uid");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized(new { error = "Không thể xác thực người dùng" });

            if (req.Type == "Business")
            {
                var business = await _context.BusinessInfos
                    .FirstOrDefaultAsync(b => b.TaxId == req.TaxId);
                
                if (business == null) return NotFound(new { error = "Không tìm thấy thông tin doanh nghiệp" });

                try
                {
                    var data = System.Text.Json.JsonSerializer.Deserialize<BusinessInfoUpdateContent>(req.Content, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data != null)
                    {
                        if (!string.IsNullOrWhiteSpace(data.FullName)) business.BusinessName = data.FullName;
                        if (!string.IsNullOrWhiteSpace(data.Representative)) business.Representative = data.Representative;
                        if (!string.IsNullOrWhiteSpace(data.BusinessField)) business.BusinessField = data.BusinessField;
                        if (!string.IsNullOrWhiteSpace(data.Address)) business.Address = data.Address;
                        
                        if (!string.IsNullOrWhiteSpace(data.FoundingDate) && DateOnly.TryParse(data.FoundingDate, out var fd))
                        {
                            business.FoundingDate = fd;
                        }
                    }
                    business.Status = "Pending";
                    business.RequestedByUserId = userId;
                    business.UpdateDate = DateTime.Now;
                    await _context.SaveChangesAsync();
                    return Ok(new { success = true, message = "Yêu cầu cập nhật doanh nghiệp đã được gửi" });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { error = "Lỗi xử lý: " + ex.Message });
                }
            }

            // Personal Info Processing
            var person = await _context.PersonalInfos
                .FirstOrDefaultAsync(p => p.TaxId == req.TaxId || p.Idnumber == req.TaxId);

            if (person == null)
                return NotFound(new { error = "Không tìm thấy thông tin với mã số này" });

            try
            {
                var data = System.Text.Json.JsonSerializer.Deserialize<PersonalInfoUpdateContent>(req.Content, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (data != null)
                {
                    if (!string.IsNullOrWhiteSpace(data.FullName)) person.FullName = data.FullName;
                    if (!string.IsNullOrWhiteSpace(data.PhoneNumber)) person.PhoneNumber = data.PhoneNumber;
                    if (!string.IsNullOrWhiteSpace(data.Email)) person.Email = data.Email;
                    if (!string.IsNullOrWhiteSpace(data.Address)) person.Address = data.Address;
                    if (!string.IsNullOrWhiteSpace(data.HouseNumber)) person.HouseNumber = data.HouseNumber;
                    if (!string.IsNullOrWhiteSpace(data.Street)) person.Street = data.Street;
                    if (!string.IsNullOrWhiteSpace(data.Ward)) person.Ward = data.Ward;
                    if (!string.IsNullOrWhiteSpace(data.District)) person.District = data.District;
                    if (!string.IsNullOrWhiteSpace(data.Province)) person.Province = data.Province;
                    if (!string.IsNullOrWhiteSpace(data.Occupation)) person.Occupation = data.Occupation;
                    
                    if (!string.IsNullOrWhiteSpace(data.DateOfBirth) && DateOnly.TryParse(data.DateOfBirth, out var dob))
                    {
                        person.DateOfBirth = dob;
                    }
                }

                person.Status = "Pending";
                person.RequestedByUserId = userId;
                person.UpdateDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Yêu cầu đã được gửi" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi xử lý: " + ex.Message });
            }
        }
    }

    public class UpdateRequestDto
    {
        public string TaxId { get; set; } = string.Empty;
        public string Type { get; set; } = "Personal";
        public string Content { get; set; } = "{}";
    }

    public class PersonalInfoUpdateContent
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? HouseNumber { get; set; }
        public string? Street { get; set; }
        public string? Ward { get; set; }
        public string? District { get; set; }
        public string? Province { get; set; }
        public string? Occupation { get; set; }
        public string? DateOfBirth { get; set; }
    }

    public class BusinessInfoUpdateContent
    {
        public string? FullName { get; set; } // Maps to BusinessName
        public string? Representative { get; set; }
        public string? BusinessField { get; set; }
        public string? Address { get; set; }
        public string? FoundingDate { get; set; }
    }
}
