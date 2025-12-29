using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;

namespace Shop.Management.Repository.Shop
{
    public class ShopRepository<T> : IShopRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ShopRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
