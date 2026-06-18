using System;

namespace AdminTaxSearch.Models.DTOs
{
    public class PublicPersonInfoDto
    {
        public string FullName { get; set; } = string.Empty;
        public string TaxId { get; set; } = string.Empty;
        public string? IdNumber { get; set; }
        public string Address { get; set; } = string.Empty; // Địa chỉ đã được mapping/làm sạch
        public string? Occupation { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? BirthPlace { get; set; }
        
        // Detailed Address Fields
        public string? HouseNumber { get; set; }
        public string? Street { get; set; }
        public string? Ward { get; set; }
        public string? District { get; set; }
        public string? Province { get; set; }
        
        // Các trường này chỉ có dữ liệu nếu là Owner, ngược lại sẽ null hoặc ẩn
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? DetailedAddress { get; set; } // Số nhà, đường...
        
        public bool IsOwner { get; set; } // Cờ để frontend biết
    }
}
