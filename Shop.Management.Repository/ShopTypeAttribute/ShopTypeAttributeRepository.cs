using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;

namespace Shop.Management.Repository.ShopTypeAttribute
{
    public class ShopTypeAttributeRepository<T> : IShopTypeAttributeRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ShopTypeAttributeRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
    }
}
