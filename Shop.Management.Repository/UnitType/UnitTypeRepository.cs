using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.UnitType;

namespace Shop.Management.Repository.UnitType
{
    public class UnitTypeRepository<T> : IUnitTypeRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public UnitTypeRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public virtual Task<Response<string>> SaveUnitType(UnitTypeDto _unitTypeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<UnitTypeDto>>> GetAllUnitType()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<UnitTypeDto>> GetByIdUnitType(int Id)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateUnitType(UnitTypeDto _unitTypeDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteUnitType(int Id, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteMultipleUnitTypes(List<int> ids, string username)
        {
            throw new NotImplementedException();
        }
    }
}
