using System;
using System.ComponentModel.DataAnnotations;

namespace Shop.Management.Entity.Auth
{
    public class RegisterDto
    {
        [Required]
        public string fullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string password { get; set; } = null!;

        public string? phone { get; set; }

        public string? companyName { get; set; }
    }
}
