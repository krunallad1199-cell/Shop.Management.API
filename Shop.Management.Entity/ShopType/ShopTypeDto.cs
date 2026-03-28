using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Shop.Management.Entity.ShopTypeAttribute;

namespace Shop.Management.Entity.ShopType
{
    public class ShopTypeDto
    {
        public int shopTypeId { get; set; }
        public string name { get; set; } = null!;
        public string? description { get; set; }
        public bool? isActive { get; set; }
        public bool isDeleted { get; set; }
        public string? createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string? updateBy { get; set; }
        public DateTime? updateDate { get; set; }
        public string? deletedBy { get; set; }
        public DateTime? deletedDate { get; set; }
        
        public List<ShopTypeAttributeDto> attributes { get; set; } = new();
    }
}
