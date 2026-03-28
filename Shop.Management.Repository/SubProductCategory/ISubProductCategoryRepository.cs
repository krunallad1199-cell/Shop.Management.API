using Shop.Management.Entity.SubProductCategory;
using Shop.Management.Entity.Comman_Respons;


namespace Shop.Management.Repository.SubProductSubProductCategory
{
    public interface ISubProductCategoryRepository<T> where T : class

    {
        Task<Response<string>> SaveSubProductCategory(SubProductCategoryDto _subProductCategoryDto, string username);
        Task<Response<List<SubProductCategoryDto>>> GetAllSubProductCategory();
        Task<Response<SubProductCategoryDto>> GetByIdSubProductCategory(int Id1);
        Task<Response<List<SubProductCategoryDto>>> GetSubProductCategoryByCategoryId(int CategoryId);
        Task<Response<string>> UpdateSubProductCategory(SubProductCategoryDto _subProductCategoryDto, string username);
        Task<Response<string>> DeleteSubProductCategory(int SubProductCategoryId, string username);
    }
    
}
