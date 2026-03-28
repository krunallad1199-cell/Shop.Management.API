using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.Repository.Shop
{
    public class ShopRepository<T> : IShopRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ShopRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }


        public virtual Task<Response<string>> SaveShop(ShopDto _ShopDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ShopDto>>> GetAllShop()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<ShopDto>> GetShopById(int Id)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateShop(ShopDto _ShopDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteShop(int Id, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteMultipleShops(List<int> ids, string username)
        {
            throw new NotImplementedException();
        }
    }
}
