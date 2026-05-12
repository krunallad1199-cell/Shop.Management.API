using Shop.Management.Entity.Auth;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.Repository.Auth
{
    public interface IAuthRepository<T> where T : class
    {
        Task<Response<LoginResponseDto>> Login(LoginDto loginDto, string jwtSecret, string jwtIssuer, string jwtAudience);
        Task<Response<string>> Register(RegisterDto registerDto);
        Task<Response<string>> CreateSubUser(CreateSubUserDto dto, int parentUserId, string parentCompanyName, string username);
        Task<Response<List<UserDto>>> GetAllCustomers();
        Task<Response<List<UserDto>>> GetSubUsers(int parentUserId);
        Task<Response<string>> AssignPages(AssignPageDto dto, int assignedByUserId);
        Task<Response<List<PagePermissionDto>>> GetAllPages();
        Task<Response<List<PagePermissionDto>>> GetUserPermissions(int userId);
        Task<Response<UserDto>> GetUserById(int userId);
        Task<Response<string>> ToggleUserActive(int userId, string username);
        Task<Response<List<RoleTemplateDto>>> GetRoleTemplates(int? parentUserId);
        Task<Response<List<ShopDto>>> GetShopsByParent(string username);
        Task<Response<List<DeveloperUserDto>>> GetDeveloperAllUsers();
    }
}
