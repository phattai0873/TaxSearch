using AdminTaxSearch.Models.DTOs;
using AdminTaxSearch.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;

namespace AdminTaxSearch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LookupController : ControllerBase
    {
        private readonly ILookupService _lookupService;

        public LookupController(ILookupService lookupService)
        {
            _lookupService = lookupService;
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new
            {
                status = "OK",
                message = "Lookup API is running",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpGet("person")]
        public async Task<IActionResult> LookupPerson([FromQuery] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { error = "ID (CCCD/MST) is required" });

            var dto = new PersonLookupDto { IdNumber = id };
            var result = await _lookupService.LookupPersonAsync(dto);
            
            if (result == null)
                return NotFound(new { error = "Không tìm thấy thông tin cá nhân" });

            return Ok(result);
        }

        [HttpGet("business")]
        public async Task<IActionResult> LookupBusiness([FromQuery] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { error = "ID (MST) is required" });

            var dto = new BusinessLookupDto { TaxId = id };
            var result = await _lookupService.LookupBusinessAsync(dto);
            
            if (result == null)
                return NotFound(new { error = "Không tìm thấy thông tin doanh nghiệp" });

            return Ok(result);
        }

        [HttpGet("administrative")]
        public async Task<IActionResult> LookupAdministrative([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { error = "Query is required" });

            var result = await _lookupService.LookupAdministrativeAsync(query);
            
            if (result == null)
                return NotFound(new { error = "Không tìm thấy thông tin hành chính" });

            return Ok(result);
        }
    }
}