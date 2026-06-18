
using AdminTaxSearch.Models.DTOs;
using AdminTaxSearch.Data;
using AdminTaxSearch.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AdminTaxSearch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchHistoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SearchHistoryController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Lấy lịch sử của chính mình (User đang đăng nhập)
        [HttpGet("my-history")]
        [Authorize]
        public async Task<IActionResult> GetMyHistory()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "uid");
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim.Value);

            var histories = await _context.SearchHistories
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.CreatedAt)
                .Select(h => new SearchHistoryDto
                {
                    InputText = h.InputText,
                    ResultText = h.ResultText,
                    CreatedAt = h.CreatedAt
                })
                .ToListAsync();

            return Ok(histories);
        }

        // ================= ADMIN SECTION =================

        // 2. Admin: Lấy danh sách User để hiển thị sidebar
        [HttpGet("admin/users")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetUsersForAdmin()
        {
            var users = await _context.Users
                .Where(u => u.RoleId != 1) // Loại bỏ admin nếu muốn, hoặc giữ lại
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.Email,
                    HistoryCount = u.SearchHistories.Count() // Đếm số lần tra cứu
                })
                .OrderByDescending(u => u.HistoryCount) // Ưu tiên người hay tra cứu lên đầu
                .ToListAsync();

            return Ok(users);
        }

        // 3. Admin: Xem lịch sử của một User cụ thể
        [HttpGet("admin/user/{userId}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetUserHistoryForAdmin(int userId)
        {
            var histories = await _context.SearchHistories
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.CreatedAt)
                .Select(h => new SearchHistoryDto
                {
                    InputText = h.InputText,
                    ResultText = h.ResultText,
                    CreatedAt = h.CreatedAt
                })
                .ToListAsync();

            return Ok(histories);
        }

        // 4. Admin: Xem lịch sử Public (Khách vãng lai)
        [HttpGet("admin/public")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetPublicHistoryForAdmin()
        {
            var histories = await _context.SearchHistories
                .Where(h => h.UserId == null)
                .OrderByDescending(h => h.CreatedAt)
                .Select(h => new SearchHistoryDto
                {
                    InputText = h.InputText,
                    ResultText = h.ResultText,
                    CreatedAt = h.CreatedAt
                })
                .ToListAsync();

            return Ok(histories);
        }
    }
}
