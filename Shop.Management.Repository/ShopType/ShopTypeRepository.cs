using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopType;

namespace Shop.Management.Repository.ShopType
{
    public class ShopTypeRepository<T> : IShopTypeRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ShopTypeRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public virtual Task<Response<string>> SaveShopType(ShopTypeDto _shopTypeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ShopTypeDto>>> GetAllShopType()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<ShopTypeDto>> GetShopTypeById(int Id)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateShopType(ShopTypeDto _shopTypeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteShopType(int Id, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteMultipleShopTypes(List<int> ids, string username)
        {
            throw new NotImplementedException();
        }
    }
}
