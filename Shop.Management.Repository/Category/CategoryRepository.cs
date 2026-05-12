using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Category;
using Shop.Management.Entity.Comman_Respons;

namespace Shop.Management.Repository.Category
{
    public class CategoryRepository<T> : ICategoryRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public CategoryRepository(AppDbContext context, ILogger logger)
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

        public virtual Task<Response<string>> SaveCategory(CategoryDto _categoryTypeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<CategoryDto>>> GetAllActiveCategories()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<CategoryDto>> GetCategoryById(int CategoryId)
        {
            throw new NotImplementedException();
        }
        public virtual Task<Response<List<CategoryDto>>> GetCategoryByShopTypeId(int ShopTypeId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateCategory(CategoryDto _categoryDto, string username)
        {
            throw new NotImplementedException();
        }
        public virtual Task<Response<string>> DeleteCategory(int CategoryId, string username)
        {
            throw new NotImplementedException();
        }
        public virtual Task<Response<string>> DeleteMultipleCategories(List<int> ids, string username)
        {
            throw new NotImplementedException();
        }
    }
    
}
