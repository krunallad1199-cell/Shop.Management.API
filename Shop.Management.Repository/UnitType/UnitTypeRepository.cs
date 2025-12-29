using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;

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
    }
}
