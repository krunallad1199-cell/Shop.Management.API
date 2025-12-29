using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;

namespace Shop.Management.Repository.ShopType
{
    public class ShopTypeRepository<T> : IShopTypeRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ShopTypeRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
