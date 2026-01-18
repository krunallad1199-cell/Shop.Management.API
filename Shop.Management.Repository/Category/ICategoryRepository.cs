
using Shop.Management.Entity.Category;
using Shop.Management.Entity.Comman_Respons;

namespace Shop.Management.Repository.Category
{
    public interface ICategoryRepository<T> where T : class
    {

        Task<Response<string>> SaveCategory(CategoryDto _categoryDto, string username);
        Task<Response<List<CategoryDto>>> GetAllActiveCategories();
        Task<Response<CategoryDto>> GetCategoryById(int Id1);
        Task<Response<string>> UpdateCategory(CategoryDto _categoryDto, string username);
        Task<Response<string>> DeleteCategory(int collectorId,string username);
    }
}
