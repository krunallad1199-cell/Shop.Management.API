
using Shop.Management.Repository.UnitType;

namespace Shop.Management.API.Configuration
{
    public interface IUnitOfWork
    {
        IUnitType UnitType { get; }

        Task CompleteAsync();

        void Dispose();
    }
}
