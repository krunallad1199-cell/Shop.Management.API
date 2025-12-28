using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class ProductAttributeValue
{
    [Key]
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public int? AttributeId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ValueString { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ValueNumber { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ValueDate { get; set; }

    public bool? ValueBool { get; set; }
}
