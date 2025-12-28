using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Entity.ProductAttributeValue
{
    public class ProductAttributeValueDto
    {
        public int id { get; set; }
        public int? productId { get; set; }
        public int? attributeId { get; set; }
        public string? valueString { get; set; }
        public decimal? valueNumber { get; set; }
        public DateTime? valueDate { get; set; }
        public bool? valueBool { get; set; }
    }
}
