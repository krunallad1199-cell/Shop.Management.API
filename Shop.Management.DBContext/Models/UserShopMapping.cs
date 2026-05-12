using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class UserShopMapping
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ShopId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime AssignedDate { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserShopMappings")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("ShopId")]
    [InverseProperty("UserShopMappings")]
    public virtual Shop Shop { get; set; } = null!;
}
