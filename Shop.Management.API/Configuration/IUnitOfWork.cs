
using Shop.Management.Repository.Attribute;
using Shop.Management.Repository.Auth;
using Shop.Management.Repository.Category;
using Shop.Management.Repository.Product;
using Shop.Management.Repository.ProductAttributeValue;
using Shop.Management.Repository.Shop;
using Shop.Management.Repository.ShopType;
using Shop.Management.Repository.ShopTypeAttribute;
using Shop.Management.Repository.SubProductCategory;
using Shop.Management.Repository.Supplier;
using Shop.Management.Repository.UnitType;
using Shop.Management.Repository.Bill;

namespace Shop.Management.API.Configuration
{
    public interface IUnitOfWork
    {
        IUnitType UnitType { get; }
        ICategory Category { get; }
        IProduct Product { get; }
       
        ISubProductCategory SubProductCategory { get; }
        ISupplier Supplier { get; }
        IProductAttributeValue ProductAttributeValue { get; }
        IShop Shop { get; }
        IShopType ShopType { get; }
        IShopTypeAttribute ShopTypeAttribute { get; }
        IAttribute Attribute { get; }
        IAuth Auth { get; }
        Shop.Management.Repository.Audit.IAuditRepository Audit { get; }
        IBill Bill { get; }



        Task CompleteAsync();

        void Dispose();
    }
}
