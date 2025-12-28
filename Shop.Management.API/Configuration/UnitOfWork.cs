

using Shop.Management.DBContext.Models;

namespace Shop.Management.API.Configuration
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        //public IAuth Auth { get; private set; }

        public UnitOfWork(AppDbContext context, IConfiguration configuration, ILogger<UnitOfWork> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;

            //Auth = new Auth(context, configuration, _logger);
         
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
