using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

[Index("StockUnitCount", Name = "UQ__Products__ACE1EF73CC864D09", IsUnique = true)]
public partial class Product
{
    [Key]
    public int ProductId { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string ProductName { get; set; } = null!;

    public int? SubCategoryId { get; set; }

    public int? SupplierId { get; set; }

    public int StockUnitCount { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? CostPrice { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? SellingPrice { get; set; }

    public int? StockQty { get; set; }

    public int? ReorderLevel { get; set; }

    public int? UnitTypeId { get; set; }

    public bool? IsActive { get; set; }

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

    [ForeignKey("SubCategoryId")]
    [InverseProperty("Products")]
    public virtual Category? SubCategory { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("Products")]
    public virtual Supplier? Supplier { get; set; }
}
