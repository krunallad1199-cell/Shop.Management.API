using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Auth;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.Repository.Auth
{
    public class AuthRepository<T> : IAuthRepository<T> where T : class
    {
        protected AppDbContext _context;
        private readonly ILogger _logger;

        public AuthRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        protected async Task LogActivity(int userId, string action, string module, int? entityId, string? detail, string? ipAddress)
        {
            try
            {
                var log = new AuditLog
                {
                    UserId = userId,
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

        public virtual Task<Response<LoginResponseDto>> Login(LoginDto loginDto, string jwtSecret, string jwtIssuer, string jwtAudience)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> Register(RegisterDto registerDto)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> CreateSubUser(CreateSubUserDto dto, int parentUserId, string parentCompanyName, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<UserDto>>> GetAllCustomers()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<UserDto>>> GetSubUsers(int parentUserId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> AssignPages(AssignPageDto dto, int assignedByUserId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<PagePermissionDto>>> GetAllPages()
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<PagePermissionDto>>> GetUserPermissions(int userId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<UserDto>> GetUserById(int userId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<string>> ToggleUserActive(int userId, string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<RoleTemplateDto>>> GetRoleTemplates(int? parentUserId)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<ShopDto>>> GetShopsByParent(string username)
        {
            throw new NotImplementedException();
        }

        public virtual Task<Response<List<DeveloperUserDto>>> GetDeveloperAllUsers()
        {
            throw new NotImplementedException();
        }
    }
}
