using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class SubUserDetail
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [StringLength(50)]
    public string? EmployeeCode { get; set; }

    public string? ProfilePhoto { get; set; }

    [StringLength(10)]
    public string? PinCode { get; set; }

    public string? Notes { get; set; }

    [StringLength(200)]
    public string? ShiftDetails { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SubUserDetail")]
    public virtual User User { get; set; } = null!;
}
