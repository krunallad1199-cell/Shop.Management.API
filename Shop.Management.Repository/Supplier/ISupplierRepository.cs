
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Supplier;

namespace Shop.Management.Repository.Supplier
{
    public interface ISupplierRepository<T> where T : class
    {
        Task<Response<string>> SaveSupplier(SupplierDto _SupplierDto, string username);
        Task<Response<List<SupplierDto>>> GetAllSupplier();
        Task<Response<SupplierDto>> GetSupplierById(int Id1);
        Task<Response<string>> UpdateSupplier(SupplierDto _SupplierDto, string username);
        Task<Response<string>> DeleteSupplier(int SupplierId, string username);
    }
}
