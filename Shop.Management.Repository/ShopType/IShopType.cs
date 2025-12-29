using Shop.Management.Entity.ShopType;
using Shop.Management.Entity.ShopTypeAttribute;
using Shop.Management.Repository.Shop;

namespace Shop.Management.Repository.ShopType
{
    public interface IShopType : IShopTypeRepository<ShopTypeDto>
    {
    }
}
