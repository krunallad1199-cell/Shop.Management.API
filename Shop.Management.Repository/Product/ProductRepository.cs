using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Product;


namespace Shop.Management.Repository.Product
{
    public class ProductRepository<T> : IProductRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ProductRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public virtual Task<Response<string>> SaveProduct(ProductDto _productDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ProductDto>>> GetAllActiveProducts()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<ProductDto>> GetProductById(int productId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateProduct(ProductDto _productDto, string username)
        {
            throw new NotImplementedException();
        }
        public virtual Task<Response<string>> DeleteProduct(int productId, string username)
        {
            throw new NotImplementedException();
        }
        public virtual Task<Response<string>> DeleteMultipleProducts(List<int> ids, string username)
        {
            throw new NotImplementedException();
        }
    }
}
