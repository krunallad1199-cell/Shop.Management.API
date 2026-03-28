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
