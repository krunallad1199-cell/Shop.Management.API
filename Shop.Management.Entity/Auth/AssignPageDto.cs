using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Shop.Management.Entity.Auth
{
    public class AssignPageDto
    {
        [Required]
        public int subUserId { get; set; }

        [Required]
        public List<PagePermissionItem> permissions { get; set; } = new();
    }

    public class PagePermissionItem
    {
        public int pageId { get; set; }
        public bool canView { get; set; }
        public bool canAdd { get; set; }
        public bool canEdit { get; set; }
        public bool canDelete { get; set; }
    }

    public class CreateSubUserDto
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

        public List<int>? shopIds { get; set; } // The shops this user can access
        public int? roleTemplateId { get; set; } // Optional role preset

        // New Detailed Fields
        public string? employeeCode { get; set; }
        public string? profilePhoto { get; set; }
        public string? pinCode { get; set; }
        public string? notes { get; set; }
        public string? shiftDetails { get; set; }
    }
}
