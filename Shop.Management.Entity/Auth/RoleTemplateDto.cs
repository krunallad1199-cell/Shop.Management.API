using System;
using System.Collections.Generic;

namespace Shop.Management.Entity.Auth
{
    public class RoleTemplateDto
    {
        public int id { get; set; }
        public string roleName { get; set; } = null!;
        public string? description { get; set; }
    }
}
