using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;

namespace Shop.Management.Repository.Supplier
{
    public class SupplierRepository<T> : ISupplierRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public SupplierRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
