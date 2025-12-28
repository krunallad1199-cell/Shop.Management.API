using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.Supplier
{
    public class SupplierDto
    {
        public int supplierId { get; set; }
        public string supplierName { get; set; } = null!;
        public string? contactPerson { get; set; }
        public string? phone { get; set; }
        public string? email { get; set; }
        public string? address { get; set; }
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
