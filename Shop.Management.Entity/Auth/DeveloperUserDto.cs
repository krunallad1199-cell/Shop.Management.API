using System;

namespace Shop.Management.Entity.Auth
{
    public class DeveloperUserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!; // Plain password or hash as requested
        public string? Phone { get; set; }
        public string RoleName { get; set; } = null!;
        public string? CompanyName { get; set; }
        public bool IsActive { get; set; }
        public string? ParentUserEmail { get; set; }
    }
}
