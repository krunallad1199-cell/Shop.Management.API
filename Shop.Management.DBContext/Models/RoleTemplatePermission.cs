using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class RoleTemplatePermission
{
    [Key]
    public int Id { get; set; }

    public int TemplateId { get; set; }

    public int PageId { get; set; }

    public bool CanView { get; set; }

    public bool CanAdd { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }

    [ForeignKey("TemplateId")]
    [InverseProperty("RoleTemplatePermissions")]
    public virtual RoleTemplate RoleTemplate { get; set; } = null!;

    [ForeignKey("PageId")]
    [InverseProperty("RoleTemplatePermissions")]
    public virtual Page Page { get; set; } = null!;
}
