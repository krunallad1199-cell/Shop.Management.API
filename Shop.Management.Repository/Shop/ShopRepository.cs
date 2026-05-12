using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.Repository.Shop
{
    public class ShopRepository<T> : IShopRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public ShopRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        protected async Task LogActivity(string username, string action, string module, int? entityId, string? detail, string? ipAddress)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == username);
                if (user == null) return;

                var log = new AuditLog
                {
                    UserId = user.UserId,
                    Action = action,
                    Module = module,
                    EntityId = entityId,
                    Detail = detail,
                    IpAddress = ipAddress,
                    CreatedDate = DateTime.Now
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Audit Log Error: {ex.Message}");
            }
        }


        public virtual Task<Response<string>> SaveShop(ShopDto _ShopDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ShopDto>>> GetAllShop()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<ShopDto>> GetShopById(int Id)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> UpdateShop(ShopDto _ShopDto, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteShop(int Id, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> DeleteMultipleShops(List<int> ids, string username)
        {
            throw new NotImplementedException();
        }
    }
}
