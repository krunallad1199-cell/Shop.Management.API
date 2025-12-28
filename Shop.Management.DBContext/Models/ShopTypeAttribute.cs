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
}
