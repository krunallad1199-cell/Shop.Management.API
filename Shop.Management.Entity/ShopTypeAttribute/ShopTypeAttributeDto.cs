using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.ShopTypeAttribute
{
    public class ShopTypeAttributeDto
    {
        public int id { get; set; }
        public int? shopTypeId { get; set; }
        public int? attributeId { get; set; }
        public bool? isRequired { get; set; }
    }
}
