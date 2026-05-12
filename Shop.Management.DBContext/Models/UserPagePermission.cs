using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class UserPagePermission
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int PageId { get; set; }

    public bool CanView { get; set; }

    public bool CanAdd { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }

    public int? AssignedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime AssignedDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserPagePermissions")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("PageId")]
    [InverseProperty("UserPagePermissions")]
    public virtual Page Page { get; set; } = null!;
}
