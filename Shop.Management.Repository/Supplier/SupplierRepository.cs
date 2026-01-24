using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Supplier;

namespace Shop.Management.Repository.Supplier
{
    public class SupplierRepository<T> : ISupplierRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public SupplierRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
        public virtual Task<Response<string>> SaveSupplier(SupplierDto _supplierDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<SupplierDto>>> GetAllSupplier()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<SupplierDto>> GetSupplierById(int Id)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateSupplier(SupplierDto _supplierDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteSupplier(int Id, string username)
        {
            throw new NotImplementedException();
        }

    }
}
