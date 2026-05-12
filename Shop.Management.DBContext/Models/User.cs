using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class User
{
    [Key]
    public int UserId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string FullName { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? PlainPassword { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    public int RoleId { get; set; }

    public int? ParentUserId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? UpdateBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdateDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DeletedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeletedDate { get; set; }

    [ForeignKey("RoleId")]
    [InverseProperty("Users")]
    public virtual Role Role { get; set; } = null!;

    [ForeignKey("ParentUserId")]
    [InverseProperty("SubUsers")]
    public virtual User? ParentUser { get; set; }

    [InverseProperty("ParentUser")]
    public virtual ICollection<User> SubUsers { get; set; } = new List<User>();

    [InverseProperty("User")]
    public virtual ICollection<UserPagePermission> UserPagePermissions { get; set; } = new List<UserPagePermission>();

    [InverseProperty("User")]
    public virtual ICollection<UserShopMapping> UserShopMappings { get; set; } = new List<UserShopMapping>();

    [InverseProperty("ParentUser")]
    public virtual ICollection<RoleTemplate> RoleTemplates { get; set; } = new List<RoleTemplate>();

    [InverseProperty("User")]
    public virtual SubUserDetail? SubUserDetail { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
