using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class Bill
{
    [Key]
    public int BillId { get; set; }

    [StringLength(50)]
    public string BillNumber { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public int ShopId { get; set; }

    public int? CustomerId { get; set; }

    [StringLength(255)]
    public string? CustomerName { get; set; }

    [StringLength(20)]
    public string? CustomerPhone { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalTaxAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CGST { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SGST { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal IGST { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal FinalAmount { get; set; }

    [StringLength(50)]
    public string PaymentMethod { get; set; } = null!;

    [StringLength(20)]
    public string PaymentStatus { get; set; } = "Paid";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ReceivedAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal BalanceAmount { get; set; }

    [StringLength(100)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [InverseProperty("Bill")]
    public virtual ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();

    [ForeignKey("ShopId")]
    public virtual Shop Shop { get; set; } = null!;
}
