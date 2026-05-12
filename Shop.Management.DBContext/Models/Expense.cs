using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class Expense
{
    [Key]
    public int ExpenseId { get; set; }

    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(100)]
    public string Category { get; set; } = null!;

    public int ShopId { get; set; }

    [StringLength(50)]
    public string PaymentMode { get; set; } = "Cash";

    [StringLength(100)]
    public string? ReferenceNumber { get; set; }

    [StringLength(100)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("ShopId")]
    public virtual Shop Shop { get; set; } = null!;
}
