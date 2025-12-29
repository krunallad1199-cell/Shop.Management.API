using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;

namespace Shop.Management.Repository.SubProductCategory
{
    public class SubProductCategoryRepository<T> : ISubProductCategoryRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public SubProductCategoryRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
