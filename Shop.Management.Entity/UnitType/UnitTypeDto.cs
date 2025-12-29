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
    }
}
