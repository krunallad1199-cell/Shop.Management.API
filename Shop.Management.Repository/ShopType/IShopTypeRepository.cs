using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopType;

namespace Shop.Management.Repository.ShopType
{
    public interface IShopTypeRepository<T> where T : class
    {
        Task<Response<string>> SaveShopType(ShopTypeDto _shopTypeDto, string username);
        Task<Response<List<ShopTypeDto>>> GetAllShopType();
        Task<Response<ShopTypeDto>> GetShopTypeById(int Id1);
        Task<Response<string>> UpdateShopType(ShopTypeDto _shopTypeDto, string username);
        Task<Response<string>> DeleteShopType(int ShopTypeId, string username);
        Task<Response<string>> DeleteMultipleShopTypes(List<int> ids, string username);
    }
}
