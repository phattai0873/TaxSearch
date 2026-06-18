using AdminTaxSearch.Data;
using AdminTaxSearch.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdminTaxSearch.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "admin")]
    public class UserManagementController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserManagementController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/users
        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.Email,
                    u.RoleId,
                    RoleName = u.RoleId == 1 ? "Admin" : "User",
                    IsActive = u.IsActive ?? true
                })
                .ToListAsync();

            return Ok(users);
        }

        // PUT: api/admin/users/{id}/toggle-status
        [HttpPut("users/{id}/toggle-status")]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null)
            {
                return NotFound(new { error = "Không tìm thấy user" });
            }

            // Toggle status
            user.IsActive = !(user.IsActive ?? true);
            
            await _context.SaveChangesAsync();

            return Ok(new 
            { 
                message = "Cập nhật trạng thái thành công",
                isActive = user.IsActive
            });
        }
    }
}
