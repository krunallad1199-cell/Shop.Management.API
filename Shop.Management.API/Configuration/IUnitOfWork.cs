
using Shop.Management.Repository.Category;
using Shop.Management.Repository.UnitType;

namespace Shop.Management.API.Configuration
{
    public interface IUnitOfWork
    {
        IUnitType UnitType { get; }
        ICategory Category { get; }

        Task CompleteAsync();

        void Dispose();
    }
}
