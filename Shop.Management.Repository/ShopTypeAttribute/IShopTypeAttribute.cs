using Shop.Management.Entity.ShopTypeAttribute;
using Shop.Management.Entity.SubProductCategory;
using Shop.Management.Repository.ShopType;

namespace Shop.Management.Repository.ShopTypeAttribute
{
    public interface IShopTypeAttribute : IShopTypeAttributeRepository<ShopTypeAttributeDto>
    {
    }
}
