using MediatR;
using Shop.Management.Entity.Auth;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.API.Configuration.AuthHendler
{
    public record class LoginQuery(LoginDto loginDto, string jwtSecret, string jwtIssuer, string jwtAudience) : IRequest<Response<LoginResponseDto>>;
    public record class RegisterQuery(RegisterDto registerDto) : IRequest<Response<string>>;
    public record class CreateSubUserQuery(CreateSubUserDto dto, int parentUserId, string parentCompanyName, string username) : IRequest<Response<string>>;
    public record class GetAllCustomersQuery() : IRequest<Response<List<UserDto>>>;
    public record class GetSubUsersQuery(int parentUserId) : IRequest<Response<List<UserDto>>>;
    public record class AssignPagesQuery(AssignPageDto dto, int assignedByUserId) : IRequest<Response<string>>;
    public record class GetAllPagesQuery() : IRequest<Response<List<PagePermissionDto>>>;
    public record class GetUserPermissionsQuery(int userId) : IRequest<Response<List<PagePermissionDto>>>;
    public record class GetUserByIdQuery(int userId) : IRequest<Response<UserDto>>;
    public record class ToggleUserActiveQuery(int userId, string username) : IRequest<Response<string>>;
    public record class GetRoleTemplatesQuery(int? parentUserId) : IRequest<Response<List<RoleTemplateDto>>>;
    public record class GetShopsByParentQuery(string username) : IRequest<Response<List<ShopDto>>>;
    public record class GetActivityLogsQuery(int? userId, string? module, int? days) : IRequest<Response<List<Shop.Management.Repository.Audit.AuditLogDto>>>;
    public record class GetDeveloperAllUsersQuery() : IRequest<Response<List<DeveloperUserDto>>>;
}
