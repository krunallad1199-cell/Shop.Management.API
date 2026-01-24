
using Shop.Management.Entity.Attribute;
using Shop.Management.Entity.Comman_Respons;

namespace Shop.Management.Repository.Attribute
{
    public interface IAttributeRepository<T> where T : class
    {

        Task<Response<string>> SaveAttribute(AttributeDto _attributeDto, string username);
        Task<Response<List<AttributeDto>>> GetAllActiveCategories();
        Task<Response<AttributeDto>> GetAttributeById(int Id1);
        Task<Response<string>> UpdateAttribute(AttributeDto _attributeDto, string username);
        Task<Response<string>> DeleteAttribute(int attributeId, string username);
    }
}
