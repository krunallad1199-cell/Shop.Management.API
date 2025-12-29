using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.ProductAttributeValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Repository.ProductAttributeValue
{
    public class ProductAttributeValue : ProductAttributeValueRepository<ProductAttributeValueDto>, IProductAttributeValue
    {
        private readonly ILogger _logger;
        public ProductAttributeValue(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
    }
}
