using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.Shop
{
    public class ShopDto
    {
        public int shopId { get; set; }
        public string name { get; set; } = null!;
        public int shopTypeId { get; set; }
        public string? shopTypeName { get; set; } // Add this
        public bool? isActive { get; set; }
        public bool isDeleted { get; set; }
        public string? createdBy { get; set; }
        public DateTime createdDate { get; set; }
        public string? updateBy { get; set; }
        public DateTime? updateDate { get; set; }
        public string? deletedBy { get; set; }
        public DateTime? deletedDate { get; set; }
    }
}
