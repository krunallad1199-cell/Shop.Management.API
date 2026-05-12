using System;

namespace Shop.Management.Entity.Auth
{
    public class PagePermissionDto
    {
        public int pageId { get; set; }
        public string pageKey { get; set; } = null!;
        public string pageName { get; set; } = null!;
        public string pageRoute { get; set; } = null!;
        public string? icon { get; set; }
        public int sortOrder { get; set; }
        public bool canView { get; set; }
        public bool canAdd { get; set; }
        public bool canEdit { get; set; }
        public bool canDelete { get; set; }
    }
}
