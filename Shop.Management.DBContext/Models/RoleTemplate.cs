using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class RoleTemplate
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string RoleName { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public int? ParentUserId { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("ParentUserId")]
    [InverseProperty("RoleTemplates")]
    public virtual User? ParentUser { get; set; }

    [InverseProperty("RoleTemplate")]
    public virtual ICollection<RoleTemplatePermission> RoleTemplatePermissions { get; set; } = new List<RoleTemplatePermission>();
}
