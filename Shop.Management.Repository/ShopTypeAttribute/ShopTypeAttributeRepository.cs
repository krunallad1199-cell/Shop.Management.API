using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopTypeAttribute;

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

        public virtual Task<Response<string>> SaveShopTypeAttribute(ShopTypeAttributeDto _shopTypeAttributeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ShopTypeAttributeDto>>> GetAllShopTypeAttribute()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ShopTypeAttributeDto>>> GetByIdShopTypeAttribute(int Id)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateShopTypeAttribute(ShopTypeAttributeDto _shopTypeAttributeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteShopTypeAttribute(int Id, string username)
        {
            throw new NotImplementedException();
        }
    }
}
