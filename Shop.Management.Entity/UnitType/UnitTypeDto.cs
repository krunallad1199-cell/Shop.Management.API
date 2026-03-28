using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.UnitType
{
    public class UnitTypeDto
    {
        public int unitTypeId { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public bool? isActive { get; set; }
        public bool? isDeleted { get; set; }
        public string? createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string? updateBy { get; set; }
        public DateTime? updateDate { get; set; }
        public string? deletedBy { get; set; }
        public DateTime? deletedDate { get; set; }
    }
}
