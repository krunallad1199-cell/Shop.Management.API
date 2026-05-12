using System;
using System.Collections.Generic;

namespace Shop.Management.Entity.Auth
{
    public class LoginResponseDto
    {
        public string token { get; set; } = null!;
        public int userId { get; set; }
        public string fullName { get; set; } = null!;
        public string email { get; set; } = null!;
        public string role { get; set; } = null!;
        public string? companyName { get; set; }
        public List<PagePermissionDto> allowedPages { get; set; } = new();
    }
}
