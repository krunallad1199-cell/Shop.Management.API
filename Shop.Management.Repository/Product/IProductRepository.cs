using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Product;

namespace Shop.Management.Repository.Product
{
    public interface IProductRepository<T> where T : class
    {

        Task<Response<string>> SaveProduct(ProductDto _productDto, string username);
        Task<Response<List<ProductDto>>> GetAllActiveProducts();
        Task<Response<ProductDto>> GetProductById(int Id1);
        Task<Response<string>> UpdateProduct(ProductDto _productDto, string username);
        Task<Response<string>> DeleteProduct(int ProductId, string username);
        Task<Response<string>> DeleteMultipleProducts(List<int> ids, string username);
    }
}
