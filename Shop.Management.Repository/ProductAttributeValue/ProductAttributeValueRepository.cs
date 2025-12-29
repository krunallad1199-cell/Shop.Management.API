using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Repository.ProductAttributeValue
{
    public class ProductAttributeValueRepository<T> : IProductAttributeValueRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ProductAttributeValueRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
