using MediatR;
using Shop.Management.Entity.Auth;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.API.Configuration.AuthHendler
{
    public class AuthHendler :
        IRequestHandler<LoginQuery, Response<LoginResponseDto>>,
        IRequestHandler<RegisterQuery, Response<string>>,
        IRequestHandler<CreateSubUserQuery, Response<string>>,
        IRequestHandler<GetAllCustomersQuery, Response<List<UserDto>>>,
        IRequestHandler<GetSubUsersQuery, Response<List<UserDto>>>,
        IRequestHandler<AssignPagesQuery, Response<string>>,
        IRequestHandler<GetAllPagesQuery, Response<List<PagePermissionDto>>>,
        IRequestHandler<GetUserPermissionsQuery, Response<List<PagePermissionDto>>>,
        IRequestHandler<GetUserByIdQuery, Response<UserDto>>,
        IRequestHandler<ToggleUserActiveQuery, Response<string>>,
        IRequestHandler<GetRoleTemplatesQuery, Response<List<RoleTemplateDto>>>,
        IRequestHandler<GetShopsByParentQuery, Response<List<ShopDto>>>,
        IRequestHandler<GetActivityLogsQuery, Response<List<Shop.Management.Repository.Audit.AuditLogDto>>>,
        IRequestHandler<GetDeveloperAllUsersQuery, Response<List<DeveloperUserDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<LoginResponseDto>> Handle(LoginQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.Login(request.loginDto, request.jwtSecret, request.jwtIssuer, request.jwtAudience);
        }

        public async Task<Response<string>> Handle(RegisterQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.Register(request.registerDto);
        }

        public async Task<Response<string>> Handle(CreateSubUserQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.CreateSubUser(request.dto, request.parentUserId, request.parentCompanyName, request.username);
        }

        public async Task<Response<List<UserDto>>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetAllCustomers();
        }

        public async Task<Response<List<UserDto>>> Handle(GetSubUsersQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetSubUsers(request.parentUserId);
        }

        public async Task<Response<string>> Handle(AssignPagesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.AssignPages(request.dto, request.assignedByUserId);
        }

        public async Task<Response<List<PagePermissionDto>>> Handle(GetAllPagesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetAllPages();
        }

        public async Task<Response<List<PagePermissionDto>>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetUserPermissions(request.userId);
        }

        public async Task<Response<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetUserById(request.userId);
        }

        public async Task<Response<string>> Handle(ToggleUserActiveQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.ToggleUserActive(request.userId, request.username);
        }

        public async Task<Response<List<RoleTemplateDto>>> Handle(GetRoleTemplatesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetRoleTemplates(request.parentUserId);
        }

        public async Task<Response<List<ShopDto>>> Handle(GetShopsByParentQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetShopsByParent(request.username);
        }

        public async Task<Response<List<Shop.Management.Repository.Audit.AuditLogDto>>> Handle(GetActivityLogsQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Audit.GetActivityLogs(request.userId, request.module, request.days);
        }

        public async Task<Response<List<DeveloperUserDto>>> Handle(GetDeveloperAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Auth.GetDeveloperAllUsers();
        }
    }
}
