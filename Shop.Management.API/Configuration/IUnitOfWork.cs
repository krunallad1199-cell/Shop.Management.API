

namespace Shop.Management.API.Configuration
{
    public interface IUnitOfWork
    {
        //IAuth Auth { get; }

        Task CompleteAsync();

        void Dispose();
    }
}
