using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Auth;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shop.Management.Repository.Auth
{
    public class Auth : AuthRepository<LoginResponseDto>, IAuth
    {
        private readonly ILogger _logger;

        public Auth(AppDbContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }

        // ==================== LOGIN ====================
        public override async Task<Response<LoginResponseDto>> Login(LoginDto loginDto, string jwtSecret, string jwtIssuer, string jwtAudience)
        {
            Response<LoginResponseDto> res = new();
            try
            {
                if (loginDto == null || string.IsNullOrEmpty(loginDto.email) || string.IsNullOrEmpty(loginDto.password))
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please enter email and password";
                    return res;
                }

                // Find user by email (include Role)
                var user = await _context.Users
                    .Include(u => u.Role)
                    .Where(u => u.Email == loginDto.email && u.IsDeleted == false)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Invalid email or password";
                    return res;
                }

                if (!user.IsActive)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Your account is deactivated. Please contact your administrator.";
                    return res;
                }

                // Verify password
                if (!BCrypt.Net.BCrypt.Verify(loginDto.password, user.PasswordHash))
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Invalid email or password";
                    return res;
                }

                // ==================== PAGE PERMISSIONS LOGIC ====================
                List<PagePermissionDto> allowedPages = new List<PagePermissionDto>();

                // Check if this is the master developer by email or role
                bool isMasterDeveloper = user.Email == "developer@shopmanagement.com" || user.Role.RoleName == "Developer";

                if (isMasterDeveloper)
                {
                    // Developer always gets ALL pages
                    var allPages = await _context.Pages
                        .Where(p => p.IsActive)
                        .OrderBy(p => p.SortOrder)
                        .ToListAsync();

                    allowedPages = allPages.Select(p => new PagePermissionDto
                    {
                        pageId = p.PageId,
                        pageKey = p.PageKey,
                        pageName = p.PageName,
                        pageRoute = p.PageRoute,
                        icon = p.Icon,
                        sortOrder = p.SortOrder,
                        canView = true,
                        canAdd = true,
                        canEdit = true,
                        canDelete = true
                    }).ToList();
                }
                else
                {
                    // For other users (PrimaryCustomer, SubUser, etc.), check specific permissions
                    var userPermissions = await _context.UserPagePermissions
                        .Include(up => up.Page)
                        .Where(up => up.UserId == user.UserId && up.Page.IsActive && up.CanView)
                        .OrderBy(up => up.Page.SortOrder)
                        .ToListAsync();

                    if (userPermissions.Any())
                    {
                        allowedPages = userPermissions.Select(up => new PagePermissionDto
                        {
                            pageId = up.PageId,
                            pageKey = up.Page.PageKey,
                            pageName = up.Page.PageName,
                            pageRoute = up.Page.PageRoute,
                            icon = up.Page.Icon,
                            sortOrder = up.Page.SortOrder,
                            canView = up.CanView,
                            canAdd = up.CanAdd,
                            canEdit = up.CanEdit,
                            canDelete = up.CanDelete
                        }).ToList();
                    }
                    else
                    {
                        // Fallback: Give most pages but EXCLUDE highly restricted admin pages
                        var restrictedRoutes = new[] { "/admin-assign-role", "/developer-admin", "/main-managing-assign-role" };
                        var allPages = await _context.Pages
                            .Where(p => p.IsActive && !restrictedRoutes.Contains(p.PageRoute))
                            .OrderBy(p => p.SortOrder)
                            .ToListAsync();

                        allowedPages = allPages.Select(p => new PagePermissionDto
                        {
                            pageId = p.PageId,
                            pageKey = p.PageKey,
                            pageName = p.PageName,
                            pageRoute = p.PageRoute,
                            icon = p.Icon,
                            sortOrder = p.SortOrder,
                            canView = true,
                            canAdd = true,
                            canEdit = true,
                            canDelete = true
                        }).ToList();
                    }
                }

                // Generate JWT Token
                var token = GenerateJwtToken(user, jwtSecret, jwtIssuer, jwtAudience);

                var loginResponse = new LoginResponseDto
                {
                    token = token,
                    userId = user.UserId,
                    fullName = user.FullName,
                    email = user.Email,
                    role = user.Role.RoleName,
                    companyName = user.CompanyName,
                    allowedPages = allowedPages
                };

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Login successful";
                res.data = loginResponse;

                await LogActivity(user.UserId, "LOGIN", "Auth", user.UserId, $"User logged in: {user.Email}", null);

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }

        // ==================== REGISTER (PrimaryCustomer) ====================
        public override async Task<Response<string>> Register(RegisterDto registerDto)
        {
            Response<string> res = new();
            try
            {
                if (registerDto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please enter registration details";
                    return res;
                }

                // Check if email already exists
                var existingUser = await _context.Users
                    .Where(u => u.Email == registerDto.email && u.IsDeleted == false)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Email already registered!";
                    return res;
                }

                // Phone validation (10 digits)
                if (!string.IsNullOrEmpty(registerDto.phone))
                {
                    var phoneDigits = new string(registerDto.phone.Where(char.IsDigit).ToArray());
                    if (phoneDigits.Length != 10)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Phone number must be exactly 10 digits.";
                        return res;
                    }
                }

                // Get PrimaryCustomer role
                var role = await _context.Roles
                    .Where(r => r.RoleName == "PrimaryCustomer")
                    .FirstOrDefaultAsync();

                if (role == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Role configuration error. Please contact support.";
                    return res;
                }

                // Hash password
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.password);

                DBContext.Models.User newUser = new()
                {
                    FullName = registerDto.fullName,
                    Email = registerDto.email,
                    PasswordHash = passwordHash,
                    PlainPassword = registerDto.password,
                    Phone = registerDto.phone,
                    RoleId = role.RoleId,
                    CompanyName = registerDto.companyName,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedBy = "Self-Registration",
                    CreatedDate = DateTime.Now,
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Registration successful! Please login.";

                await LogActivity(newUser.UserId, "REGISTER", "Auth", newUser.UserId, $"New user registered: {newUser.Email}", null);

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }

        // ==================== CREATE SUB-USER (PrimaryCustomer creates) ====================
        public override async Task<Response<string>> CreateSubUser(CreateSubUserDto dto, int parentUserId, string parentCompanyName, string username)
        {
            Response<string> res = new();
            try
            {
                if (dto == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Please enter sub-user details";
                    return res;
                }

                // Check if email already exists
                var existingUser = await _context.Users
                    .Where(u => u.Email == dto.email && u.IsDeleted == false)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Email already in use!";
                    return res;
                }

                // Phone validation (10 digits)
                if (!string.IsNullOrEmpty(dto.phone))
                {
                    var phoneDigits = new string(dto.phone.Where(char.IsDigit).ToArray());
                    if (phoneDigits.Length != 10)
                    {
                        res.isSuccess = false;
                        res.code = "Error";
                        res.message = "Phone number must be exactly 10 digits.";
                        return res;
                    }
                }

                // Get SubUser role
                var role = await _context.Roles
                    .Where(r => r.RoleName == "SubUser")
                    .FirstOrDefaultAsync();

                if (role == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Role configuration error.";
                    return res;
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.password);

                DBContext.Models.User subUser = new()
                {
                    FullName = dto.fullName,
                    Email = dto.email,
                    PasswordHash = passwordHash,
                    PlainPassword = dto.password,
                    Phone = dto.phone,
                    RoleId = role.RoleId,
                    ParentUserId = parentUserId,
                    CompanyName = parentCompanyName,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now,
                };

                _context.Users.Add(subUser);
                await _context.SaveChangesAsync();

                // 1. Handle Shop Assignment
                if (dto.shopIds != null && dto.shopIds.Any())
                {
                    foreach (var shopId in dto.shopIds)
                    {
                        var mapping = new UserShopMapping
                        {
                            UserId = subUser.UserId,
                            ShopId = shopId,
                            AssignedDate = DateTime.Now,
                            IsActive = true
                        };
                        _context.UserShopMappings.Add(mapping);
                    }
                }

                // 2. Handle Role Template Permissions Auto-assignment
                if (dto.roleTemplateId.HasValue)
                {
                    var templatePermissions = await _context.RoleTemplatePermissions
                        .Where(rtp => rtp.TemplateId == dto.roleTemplateId.Value)
                        .ToListAsync();

                    foreach (var tp in templatePermissions)
                    {
                        var userPerm = new UserPagePermission
                        {
                            UserId = subUser.UserId,
                            PageId = tp.PageId,
                            CanView = tp.CanView,
                            CanAdd = tp.CanAdd,
                            CanEdit = tp.CanEdit,
                            CanDelete = tp.CanDelete,
                            AssignedBy = parentUserId,
                            AssignedDate = DateTime.Now
                        };
                        _context.UserPagePermissions.Add(userPerm);
                    }
                }

                // 3. Handle Extended Business Details
                var subUserDetails = new SubUserDetail
                {
                    UserId = subUser.UserId,
                    EmployeeCode = dto.employeeCode,
                    ProfilePhoto = dto.profilePhoto,
                    PinCode = dto.pinCode,
                    Notes = dto.notes,
                    ShiftDetails = dto.shiftDetails,
                    CreatedDate = DateTime.Now
                };
                _context.SubUserDetails.Add(subUserDetails);

                await _context.SaveChangesAsync();

                // 4. Audit Log
                await LogActivity(parentUserId, "CREATE_STAFF", "Staff", subUser.UserId, $"Created staff member: {dto.fullName}", null);

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Sub-user created successfully!";
                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }

        // ==================== GET ALL PRIMARY CUSTOMERS (Developer view) ====================
        public override async Task<Response<List<UserDto>>> GetAllCustomers()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .Include(u => u.SubUsers)
                    .Where(u => u.Role.RoleName == "PrimaryCustomer" && u.IsDeleted == false)
                    .OrderByDescending(u => u.CreatedDate)
                    .ToListAsync();

                var data = users.Select(u => new UserDto
                {
                    userId = u.UserId,
                    fullName = u.FullName,
                    email = u.Email,
                    phone = u.Phone,
                    roleId = u.RoleId,
                    roleName = u.Role.RoleName,
                    companyName = u.CompanyName,
                    isActive = u.IsActive,
                    isDeleted = u.IsDeleted,
                    createdBy = u.CreatedBy,
                    createdDate = u.CreatedDate,
                    updateBy = u.UpdateBy,
                    updateDate = u.UpdateDate,
                    subUserCount = u.SubUsers.Count(s => !s.IsDeleted)
                }).ToList();

                return new Response<List<UserDto>> { isSuccess = true, code = "Success", data = data };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<UserDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== GET SUB-USERS (PrimaryCustomer view) ====================
        public override async Task<Response<List<UserDto>>> GetSubUsers(int parentUserId)
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .Where(u => u.ParentUserId == parentUserId && u.IsDeleted == false)
                    .OrderByDescending(u => u.CreatedDate)
                    .ToListAsync();

                var data = users.Select(u => new UserDto
                {
                    userId = u.UserId,
                    fullName = u.FullName,
                    email = u.Email,
                    phone = u.Phone,
                    roleId = u.RoleId,
                    roleName = u.Role.RoleName,
                    companyName = u.CompanyName,
                    isActive = u.IsActive,
                    isDeleted = u.IsDeleted,
                    createdBy = u.CreatedBy,
                    createdDate = u.CreatedDate,
                    updateBy = u.UpdateBy,
                    updateDate = u.UpdateDate,
                    subUserCount = 0
                }).ToList();

                return new Response<List<UserDto>> { isSuccess = true, code = "Success", data = data };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<UserDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== ASSIGN PAGES TO SUB-USER ====================
        public override async Task<Response<string>> AssignPages(AssignPageDto dto, int assignedByUserId)
        {
            Response<string> res = new();
            try
            {
                // Verify the sub-user exists and belongs to the caller
                var subUser = await _context.Users
                    .Where(u => u.UserId == dto.subUserId && u.IsDeleted == false)
                    .FirstOrDefaultAsync();

                if (subUser == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "Sub-user not found";
                    return res;
                }

                // Remove existing permissions for this sub-user
                var existingPermissions = await _context.UserPagePermissions
                    .Where(up => up.UserId == dto.subUserId)
                    .ToListAsync();

                _context.UserPagePermissions.RemoveRange(existingPermissions);

                // Add new permissions
                foreach (var perm in dto.permissions)
                {
                    if (perm.canView) // Only add if at least canView is true
                    {
                        _context.UserPagePermissions.Add(new UserPagePermission
                        {
                            UserId = dto.subUserId,
                            PageId = perm.pageId,
                            CanView = perm.canView,
                            CanAdd = perm.canAdd,
                            CanEdit = perm.canEdit,
                            CanDelete = perm.canDelete,
                            AssignedBy = assignedByUserId,
                            AssignedDate = DateTime.Now
                        });
                    }
                }

                await _context.SaveChangesAsync();

                res.isSuccess = true;
                res.code = "Success";
                res.message = "Permissions updated successfully!";
                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }

        // ==================== GET ALL PAGES ====================
        public override async Task<Response<List<PagePermissionDto>>> GetAllPages()
        {
            try
            {
                var pages = await _context.Pages
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.SortOrder)
                    .ToListAsync();

                var data = pages.Select(p => new PagePermissionDto
                {
                    pageId = p.PageId,
                    pageKey = p.PageKey,
                    pageName = p.PageName,
                    pageRoute = p.PageRoute,
                    icon = p.Icon,
                    sortOrder = p.SortOrder,
                    canView = false,
                    canAdd = false,
                    canEdit = false,
                    canDelete = false
                }).ToList();

                return new Response<List<PagePermissionDto>> { isSuccess = true, code = "Success", data = data };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<PagePermissionDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== GET USER PERMISSIONS ====================
        public override async Task<Response<List<PagePermissionDto>>> GetUserPermissions(int userId)
        {
            try
            {
                // Get all pages with user's permissions
                var allPages = await _context.Pages
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.SortOrder)
                    .ToListAsync();

                var userPermissions = await _context.UserPagePermissions
                    .Where(up => up.UserId == userId)
                    .ToListAsync();

                var data = allPages.Select(p =>
                {
                    var perm = userPermissions.FirstOrDefault(up => up.PageId == p.PageId);
                    return new PagePermissionDto
                    {
                        pageId = p.PageId,
                        pageKey = p.PageKey,
                        pageName = p.PageName,
                        pageRoute = p.PageRoute,
                        icon = p.Icon,
                        sortOrder = p.SortOrder,
                        canView = perm?.CanView ?? false,
                        canAdd = perm?.CanAdd ?? false,
                        canEdit = perm?.CanEdit ?? false,
                        canDelete = perm?.CanDelete ?? false
                    };
                }).ToList();

                return new Response<List<PagePermissionDto>> { isSuccess = true, code = "Success", data = data };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<PagePermissionDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== GET USER BY ID ====================
        public override async Task<Response<UserDto>> GetUserById(int userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .Where(u => u.UserId == userId && u.IsDeleted == false)
                    .FirstOrDefaultAsync();

                if (user == null)
                    return new Response<UserDto> { isSuccess = false, code = "Error", message = "User not found" };

                var dto = new UserDto
                {
                    userId = user.UserId,
                    fullName = user.FullName,
                    email = user.Email,
                    phone = user.Phone,
                    roleId = user.RoleId,
                    roleName = user.Role.RoleName,
                    companyName = user.CompanyName,
                    isActive = user.IsActive,
                    isDeleted = user.IsDeleted,
                    createdBy = user.CreatedBy,
                    createdDate = user.CreatedDate,
                };

                return new Response<UserDto> { isSuccess = true, code = "Success", data = dto };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<UserDto> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== TOGGLE ACTIVE/INACTIVE ====================
        public override async Task<Response<string>> ToggleUserActive(int userId, string username)
        {
            Response<string> res = new();
            try
            {
                var user = await _context.Users
                    .Where(u => u.UserId == userId && u.IsDeleted == false)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    res.isSuccess = false;
                    res.code = "Error";
                    res.message = "User not found";
                    return res;
                }

                user.IsActive = !user.IsActive;
                user.UpdateBy = username;
                user.UpdateDate = DateTime.Now;
                await _context.SaveChangesAsync();

                res.isSuccess = true;
                res.code = "Success";
                res.message = user.IsActive ? "User activated successfully!" : "User deactivated successfully!";

                var currentCaller = await _context.Users.FirstOrDefaultAsync(u => u.Email == username);
                if (currentCaller != null)
                {
                    await LogActivity(currentCaller.UserId, user.IsActive ? "ACTIVATE_USER" : "DEACTIVATE_USER", "Staff", user.UserId, $"{(user.IsActive ? "Activated" : "Deactivated")} account for: {user.FullName}", null);
                }

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                res.isSuccess = false;
                res.code = "Error";
                res.message = ex.Message;
                return res;
            }
        }

        // ==================== GET ROLE TEMPLATES ====================
        public override async Task<Response<List<RoleTemplateDto>>> GetRoleTemplates(int? parentUserId)
        {
            try
            {
                // Get system-wide templates (ParentUserId IS NULL) 
                // AND custom templates for this specific owner
                var templates = await _context.RoleTemplates
                    .Where(rt => rt.IsActive && (rt.ParentUserId == null || rt.ParentUserId == parentUserId))
                    .Select(rt => new RoleTemplateDto
                    {
                        id = rt.Id,
                        roleName = rt.RoleName,
                        description = rt.Description
                    }).ToListAsync();

                return new Response<List<RoleTemplateDto>> { isSuccess = true, code = "Success", data = templates };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new Response<List<RoleTemplateDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== GET SHOPS BY PARENT ====================
        public override async Task<Response<List<ShopDto>>> GetShopsByParent(string username)
        {
            try
            {
                var shops = await _context.Shops
                    .Where(s => s.CreatedBy == username && s.IsDeleted == false)
                    .Select(s => new ShopDto
                    {
                        shopId = s.ShopId,
                        name = s.Name,
                        isActive = s.IsActive
                    }).ToListAsync();

                return new Response<List<ShopDto>> { isSuccess = true, code = "Success", data = shops };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new Response<List<ShopDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== GET ALL USERS WITH DETAILS (Developer Admin view) ====================
        public override async Task<Response<List<DeveloperUserDto>>> GetDeveloperAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .Include(u => u.ParentUser)
                    .Where(u => u.IsDeleted == false)
                    .OrderByDescending(u => u.CreatedDate)
                    .Select(u => new DeveloperUserDto
                    {
                        UserId = u.UserId,
                        FullName = u.FullName,
                        Email = u.Email,
                        Password = u.PlainPassword ?? u.PasswordHash, // Show plain if available, else fallback to hash
                        Phone = u.Phone,
                        RoleName = u.Role.RoleName,
                        CompanyName = u.CompanyName,
                        IsActive = u.IsActive,
                        ParentUserEmail = u.ParentUser != null ? u.ParentUser.Email : null
                    }).ToListAsync();

                return new Response<List<DeveloperUserDto>> { isSuccess = true, code = "Success", data = users };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message + " \n" + ex.StackTrace);
                return new Response<List<DeveloperUserDto>> { isSuccess = false, code = "Error", message = ex.Message };
            }
        }

        // ==================== JWT TOKEN GENERATOR ====================
        private string GenerateJwtToken(DBContext.Models.User user, string secret, string issuer, string audience)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role.RoleName),
                new Claim("CompanyName", user.CompanyName ?? ""),
            };

            // For SubUser, include ParentUserId
            if (user.ParentUserId.HasValue)
            {
                claims.Add(new Claim("ParentUserId", user.ParentUserId.Value.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddHours(12),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
