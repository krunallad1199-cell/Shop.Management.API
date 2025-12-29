using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.ShopType;
using Shop.Management.Repository.Shop;

namespace Shop.Management.Repository.ShopType
{
    public class ShopType : ShopTypeRepository<ShopTypeDto>, IShopType
    {
        private readonly ILogger _logger;
        public ShopType(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
    }
}
