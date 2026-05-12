using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class AuditLog
{
    [Key]
    public long Id { get; set; }

    public int UserId { get; set; }

    [StringLength(50)]
    public string Action { get; set; } = null!;

    [StringLength(100)]
    public string Module { get; set; } = null!;

    public int? EntityId { get; set; }

    public string? Detail { get; set; }

    [StringLength(50)]
    public string? IpAddress { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("AuditLogs")]
    public virtual User User { get; set; } = null!;
}
