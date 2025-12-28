using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.SubProductCategory
{
    public class SubProductCategoryDto
    {
        public int subCategoryId { get; set; }
        public string subCategoryName { get; set; } = null!;
        public int? categoryId { get; set; }
        public bool? isActive { get; set; }
        public bool isDeleted { get; set; }
        public string? createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string? updateBy { get; set; }
        public DateTime? updatedDate { get; set; }
        public string? deletedBy { get; set; }
        public DateTime? deletedDate { get; set; }
    }
}
