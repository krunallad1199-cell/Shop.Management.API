using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Management.Repository.Product
{
    public class ProductRepository<T> : IProductRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ProductRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
