
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ProductAttributeValue;

namespace Shop.Management.Repository.ProductAttributeValue
{
    public interface IProductAttributeValueRepository<T> where T : class
    {
        Task<Response<string>> SaveProductAttributeValue(ProductAttributeValueDto _productAttributeValueDto, string username);
        Task<Response<List<ProductAttributeValueDto>>> GetAllProductAttributeValue();
        Task<Response<ProductAttributeValueDto>> GetByIdProductAttributeValue(int Id1);
        Task<Response<string>> UpdateProductAttributeValue(ProductAttributeValueDto _productAttributeValueDto, string username);
        Task<Response<string>> DeleteProductAttributeValue(int productAttributeValueId, string username);
    }
}
