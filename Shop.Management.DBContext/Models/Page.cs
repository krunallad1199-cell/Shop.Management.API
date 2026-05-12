using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class Page
{
    [Key]
    public int PageId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string PageKey { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string PageName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string PageRoute { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Icon { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Page")]
    public virtual ICollection<UserPagePermission> UserPagePermissions { get; set; } = new List<UserPagePermission>();

    [InverseProperty("Page")]
    public virtual ICollection<RoleTemplatePermission> RoleTemplatePermissions { get; set; } = new List<RoleTemplatePermission>();
}
