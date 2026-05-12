

using Shop.Management.DBContext.Models;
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
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public IUnitType UnitType { get; private set; }
        public ICategory Category { get; private set; }
        public IProduct Product { get; private set; }
        public IShop Shop { get; private set; }
        public IShopType ShopType { get; private set; }
        public ISubProductCategory SubProductCategory { get; private set; }
        public ISupplier Supplier { get; private set; }

       public IShopTypeAttribute ShopTypeAttribute { get; private set; }

        public IProductAttributeValue ProductAttributeValue { get; private set; }

        public IAttribute Attribute { get; private set; }

        public IAuth Auth { get; private set; }
        public Repository.Audit.IAuditRepository Audit { get; private set; }
        public IBill Bill { get; private set; }

       

        public UnitOfWork(AppDbContext context, IConfiguration configuration, ILogger<UnitOfWork> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;

            UnitType = new Repository.UnitType.UnitType(context, _logger);
            Category = new Repository.Category.Category(context, _logger);
            Product = new Repository.Product.Product(context, _logger);
            ProductAttributeValue = new Repository.ProductAttributeValue.ProductAttributeValue(context, _logger);
            Shop = new Repository.Shop.Shop(context, _logger);
            SubProductCategory = new Repository.SubProductCategory.SubProductCategory(context, _logger);
            Supplier = new Repository.Supplier.Supplier(context, _logger);
            ShopType = new Repository.ShopType.ShopType(context, _logger);
            Attribute = new Repository.Attribute.Attribute(context, _logger);
            ShopTypeAttribute = new Repository.ShopTypeAttribute.ShopTypeAttribute(context, _logger);
            Auth = new Repository.Auth.Auth(context, _logger);
            Audit = new Repository.Audit.Audit(context, _logger);
            Bill = new BillRepository(context, _logger);

        }

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
