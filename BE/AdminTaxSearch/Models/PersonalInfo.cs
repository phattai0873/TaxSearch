using AdminTaxSearch.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public partial class PersonalInfo
{
    public int PersonId { get; set; }

    public int? ScrapeResultId { get; set; }
    public string FullName { get; set; } = null!;
    public string? Idnumber { get; set; }
    public string? TaxId { get; set; }
    public DateOnly? DateOfBirth { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; } // Địa chỉ gốc (raw)
    
    // Các trường chi tiết mới
    [MaxLength(100)]
    public string? HouseNumber { get; set; } // Số nhà, tổ, khóm
    [MaxLength(200)]
    public string? Street { get; set; }      // Tên đường
    [MaxLength(100)]
    public string? Ward { get; set; }        // Phường/Xã
    [MaxLength(100)]
    public string? District { get; set; }    // Quận/Huyện
    [MaxLength(100)]
    public string? Province { get; set; }    // Tỉnh/TP

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }
    [MaxLength(100)]
    public string? Email { get; set; }

    public string? Occupation { get; set; }
    public DateTime? UpdateDate { get; set; }
    
    // Trạng thái duyệt: "Pending", "Approved", "Rejected", null (chưa cập nhật)
    [MaxLength(20)]
    public string? Status { get; set; }
    
    // User gửi yêu cầu cập nhật (user điền form)
    public int? RequestedByUserId { get; set; }
    
    // User sở hữu thông tin này (sau khi admin approve)
    public int? UserId { get; set; }

    public virtual ScrapeResult? ScrapeResult { get; set; }

    public virtual ICollection<SearchHistory>? SearchHistories { get; set; }
}
