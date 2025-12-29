using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.ShopTypeAttribute;
using Shop.Management.Entity.SubProductCategory;
using Shop.Management.Repository.ShopType;

namespace Shop.Management.Repository.ShopTypeAttribute
{
    public class ShopTypeAttribute : ShopTypeAttributeRepository<ShopTypeAttributeDto>, IShopTypeAttribute
    {
        private readonly ILogger _logger;
        public ShopTypeAttribute(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
    }
}
