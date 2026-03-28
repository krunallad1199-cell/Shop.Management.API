using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.SubProductCategory;
using Shop.Management.Repository.SubProductSubProductCategory;


namespace Shop.Management.Repository.SubProductCategory
{
    public class SubProductCategoryRepository<T> : ISubProductCategoryRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public SubProductCategoryRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public virtual Task<Response<string>> SaveSubProductCategory(SubProductCategoryDto _subProductCategoryDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<SubProductCategoryDto>>> GetAllSubProductCategory()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<SubProductCategoryDto>> GetByIdSubProductCategory(int Id)
        {
            throw new NotImplementedException();
        }
        public virtual Task<Response<List<SubProductCategoryDto>>> GetSubProductCategoryByCategoryId(int CategoryId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateSubProductCategory(SubProductCategoryDto _SubProductCategoryDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteSubProductCategory(int Id, string username)
        {
            throw new NotImplementedException();
        }
    }
}
