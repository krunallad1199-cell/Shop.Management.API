

using Shop.Management.DBContext.Models;
using Shop.Management.Repository.Category;
using Shop.Management.Repository.UnitType;

namespace Shop.Management.API.Configuration
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public IUnitType UnitType { get; private set; }
        public ICategory Category { get; private set; }

        public UnitOfWork(AppDbContext context, IConfiguration configuration, ILogger<UnitOfWork> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;

            UnitType = new Repository.UnitType.UnitType(context, _logger);
            Category = new Repository.Category.Category(context, _logger);
         
        }

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
