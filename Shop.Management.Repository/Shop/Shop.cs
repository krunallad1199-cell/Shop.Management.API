using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Shop;

namespace Shop.Management.Repository.Shop
{
    public class Shop : ShopRepository<ShopDto>, IShop
    {
        private readonly ILogger _logger;
        public Shop(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
    }
}
