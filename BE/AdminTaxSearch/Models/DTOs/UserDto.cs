namespace AdminTaxSearch.Models.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int RoleId { get; set; }
        public bool? IsActive { get; set; }
        public string UserType { get; set; } = "Personal";
    }

}
