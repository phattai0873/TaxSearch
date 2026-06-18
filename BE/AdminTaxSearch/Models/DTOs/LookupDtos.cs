using System;

namespace AdminTaxSearch.Models.DTOs
{
    // DTO cho request tra cứu cá nhân
    public class PersonLookupDto
    {
        public string? IdNumber { get; set; }  // CCCD
        public string? TaxId { get; set; }      // MST cá nhân
    }

    // DTO cho response thông tin cá nhân
    public class PersonInfoDto
    {
        public int PersonId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? IdNumber { get; set; }
        public string? TaxId { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? Occupation { get; set; }
        public DateTime? UpdateDate { get; set; }
    }

    // DTO cho request tra cứu doanh nghiệp
    public class BusinessLookupDto
    {
        public string TaxId { get; set; } = string.Empty;  // MST doanh nghiệp
    }

    // DTO cho response thông tin doanh nghiệp
    public class BusinessInfoDto
    {
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string TaxId { get; set; } = string.Empty;
        public string? HeadOffice { get; set; }
        public string? Representative { get; set; }
        public string? BusinessField { get; set; }
        public string? BusinessType { get; set; }
        public string? Address { get; set; }
        public DateOnly? FoundingDate { get; set; }
        public string? Status { get; set; }
    }
}