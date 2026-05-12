using System;
using System.ComponentModel.DataAnnotations;

namespace Shop.Management.Entity.Auth
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string email { get; set; } = null!;

        [Required]
        public string password { get; set; } = null!;
    }
}
