using Azure;
using Shop.Management.Entity.Category;
using Shop.Management.Entity.UnitType;

namespace Shop.Management.Repository.Category
{
    public interface ICategory : ICategoryRepository<CategoryDto>
    {
    }
}
