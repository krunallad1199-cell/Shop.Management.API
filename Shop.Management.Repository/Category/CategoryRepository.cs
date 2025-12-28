using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;

namespace Shop.Management.Repository.Category
{
    public class CategoryRepository<T> : ICategoryRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public CategoryRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        //public virtual Task<Response<string>> SaveCollector(CollectorData idata, string username)
        //{
        //    throw new NotImplementedException();
        //}
    }
    
}
