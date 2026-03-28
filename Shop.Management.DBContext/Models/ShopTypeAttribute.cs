using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class ShopTypeAttribute
{
    [Key]
    public int Id { get; set; }

    public int? ShopTypeId { get; set; }

    public int? AttributeId { get; set; }

    public bool? IsRequired { get; set; }

    public bool? IsActive { get; set; }

    public bool IsDeleted { get; set; }

    [StringLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    [StringLength(100)]
    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    [StringLength(100)]
    public string? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }
}
