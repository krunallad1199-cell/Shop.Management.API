
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.Repository.Shop
{
    public interface IShopRepository<T> where T : class
    {

        Task<Response<string>> SaveShop(ShopDto _shopDto, string username);
        Task<Response<List<ShopDto>>> GetAllShop();
        Task<Response<ShopDto>> GetShopById(int Id1);
        Task<Response<string>> UpdateShop(ShopDto _shopDto, string username);
        Task<Response<string>> DeleteShop(int shopId, string username);
        Task<Response<string>> DeleteMultipleShops(List<int> ids, string username);
    }
}
