using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

[Table("SubProduct_Categories")]
public partial class SubProductCategory
{
    [Key]
    public int SubCategoryId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SubCategoryName { get; set; } = null!;

    public int? CategoryId { get; set; }

    public bool? IsActive { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? UpdateBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DeletedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeletedDate { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("InverseCategory")]
    public virtual SubProductCategory? Category { get; set; }

    [InverseProperty("Category")]
    public virtual ICollection<SubProductCategory> InverseCategory { get; set; } = new List<SubProductCategory>();
}
