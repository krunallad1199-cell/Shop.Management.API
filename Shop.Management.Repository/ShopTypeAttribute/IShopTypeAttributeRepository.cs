using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopTypeAttribute;

namespace Shop.Management.Repository.ShopTypeAttribute
{
    public interface IShopTypeAttributeRepository<T> where T : class
    {
        Task<Response<string>> SaveShopTypeAttribute(ShopTypeAttributeDto _unitTypeDto, string username);
        Task<Response<List<ShopTypeAttributeDto>>> GetAllShopTypeAttribute();
        Task<Response<List<ShopTypeAttributeDto>>> GetByIdShopTypeAttribute(int Id);
        Task<Response<string>> UpdateShopTypeAttribute(ShopTypeAttributeDto _unitTypeDto, string username);
        Task<Response<string>> DeleteShopTypeAttribute(int Id, string username);
    }
}
