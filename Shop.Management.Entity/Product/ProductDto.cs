using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.Product
{
    public class ProductDto
    {
        public int productId { get; set; }
        public int stockUnitCount { get; set; }
        public string productName { get; set; } = null!;
        public int? subCategoryId { get; set; }
        public int? supplierId { get; set; }
        public decimal? costPrice { get; set; }
        public decimal? sellingPrice { get; set; }
        public int? stockQty { get; set; }
        public int? reorderLevel { get; set; }
        public int? unitTypeId { get; set; }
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
