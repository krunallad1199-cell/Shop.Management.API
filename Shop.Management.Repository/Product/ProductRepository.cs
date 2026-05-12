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

        protected async Task LogActivity(string username, string action, string module, int? entityId, string? detail, string? ipAddress)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == username);
                if (user == null) return;

                var log = new AuditLog
                {
                    UserId = user.UserId,
                    Action = action,
                    Module = module,
                    EntityId = entityId,
                    Detail = detail,
                    IpAddress = ipAddress,
                    CreatedDate = DateTime.Now
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Audit Log Error: {ex.Message}");
            }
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
