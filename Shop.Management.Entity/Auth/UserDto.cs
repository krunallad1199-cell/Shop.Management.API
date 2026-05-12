using System;
using System.Collections.Generic;

namespace Shop.Management.Entity.Auth
{
    public class UserDto
    {
        public int userId { get; set; }
        public string fullName { get; set; } = null!;
        public string email { get; set; } = null!;
        public string? phone { get; set; }
        public int roleId { get; set; }
        public string roleName { get; set; } = null!;
        public int? parentUserId { get; set; }
        public string? companyName { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
        public string? createdBy { get; set; }
        public DateTime createdDate { get; set; }
        public string? updateBy { get; set; }
        public DateTime? updateDate { get; set; }
        public int subUserCount { get; set; }
    }
}
