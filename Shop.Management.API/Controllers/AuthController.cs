using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.AuthHendler;
using Shop.Management.Entity.Auth;
using Shop.Management.Entity.Comman_Respons;
using System.Security.Claims;

namespace Shop.Management.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthController(IMediator Mediator, IMapper mapper, IConfiguration configuration)
        {
            _Mediator = Mediator;
            _mapper = mapper;
            _configuration = configuration;
        }

        // ==================== LOGIN (Public) ====================
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var jwtSecret = _configuration["JWTAuth:SecretKey"] ?? string.Empty;
            var jwtIssuer = _configuration["JWTAuth:ValidIssuerURL"] ?? string.Empty;
            var jwtAudience = _configuration["JWTAuth:ValidAudience"] ?? string.Empty;

            var response = await _Mediator.Send(new LoginQuery(loginDto, jwtSecret, jwtIssuer, jwtAudience));

            if (response == null)
                return NotFound();

            if (!response.isSuccess)
                return Unauthorized(response);

            return Ok(response);
        }

        // ==================== REGISTER (Public - PrimaryCustomer self-registration) ====================
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var response = await _Mediator.Send(new RegisterQuery(registerDto));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);
            return Ok(objdata);
        }

        // ==================== GET CURRENT USER PROFILE (Authenticated) ====================
        [Authorize]
        [HttpGet]
        [Route("Me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized(new Response<string> { isSuccess = false, code = "Error", message = "Invalid token" });

            var response = await _Mediator.Send(new GetUserByIdQuery(userId));
            if (response == null)
                return NotFound();

            return Ok(response);
        }

        // ==================== CREATE SUB-USER (PrimaryCustomer only) ====================
        [Authorize(Roles = "PrimaryCustomer")]
        [HttpPost]
        [Route("CreateSubUser")]
        public async Task<IActionResult> CreateSubUser([FromBody] CreateSubUserDto dto)
        {
            var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            var companyName = HttpContext.User.FindFirst("CompanyName")?.Value ?? string.Empty;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int parentUserId))
                return Unauthorized(new Response<string> { isSuccess = false, code = "Error", message = "Invalid token" });

            var response = await _Mediator.Send(new CreateSubUserQuery(dto, parentUserId, companyName, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);
            return Ok(objdata);
        }

        // ==================== GET ALL CUSTOMERS (Developer only) ====================
        [Authorize(Roles = "Developer")]
        [HttpGet]
        [Route("GetAllCustomers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var response = await _Mediator.Send(new GetAllCustomersQuery());
            if (response == null)
                return NotFound();

            return Ok(response);
        }

        // ==================== GET MY SUB-USERS (PrimaryCustomer only) ====================
        [Authorize(Roles = "PrimaryCustomer")]
        [HttpGet]
        [Route("GetMySubUsers")]
        public async Task<IActionResult> GetMySubUsers()
        {
            var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int parentUserId))
                return Unauthorized(new Response<string> { isSuccess = false, code = "Error", message = "Invalid token" });

            var response = await _Mediator.Send(new GetSubUsersQuery(parentUserId));
            if (response == null)
                return NotFound();

            return Ok(response);
        }

        // ==================== ASSIGN PAGES TO USER (PrimaryCustomer / Developer) ====================
        [Authorize(Roles = "PrimaryCustomer,Developer")]
        [HttpPost]
        [Route("AssignPages")]
        public async Task<IActionResult> AssignPages([FromBody] AssignPageDto dto)
        {
            var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int assignedByUserId))
                return Unauthorized(new Response<string> { isSuccess = false, code = "Error", message = "Invalid token" });

            var response = await _Mediator.Send(new AssignPagesQuery(dto, assignedByUserId));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);
            return Ok(objdata);
        }

        // ==================== GET SUB-USERS BY PARENT (Developer only) ====================
        [Authorize(Roles = "Developer")]
        [HttpGet]
        [Route("GetSubUsers")]
        public async Task<IActionResult> GetSubUsers(int parentUserId)
        {
            var response = await _Mediator.Send(new GetSubUsersQuery(parentUserId));
            if (response == null)
                return NotFound();

            return Ok(response);
        }

        // ==================== GET ALL PAGES (Authenticated) ====================
        [Authorize]
        [HttpGet]
        [Route("GetAllPages")]
        public async Task<IActionResult> GetAllPages()
        {
            var response = await _Mediator.Send(new GetAllPagesQuery());
            if (response == null)
                return NotFound();

            return Ok(response);
        }

        // ==================== GET USER PERMISSIONS (Authenticated) ====================
        [Authorize(Roles = "PrimaryCustomer,Developer")]
        [HttpGet]
        [Route("GetUserPermissions")]
        public async Task<IActionResult> GetUserPermissions(int userId)
        {
            var response = await _Mediator.Send(new GetUserPermissionsQuery(userId));
            if (response == null)
                return NotFound();

            return Ok(response);
        }

        // ==================== TOGGLE USER ACTIVE (PrimaryCustomer / Developer) ====================
        [Authorize(Roles = "PrimaryCustomer,Developer")]
        [HttpPost]
        [Route("ToggleUserActive")]
        public async Task<IActionResult> ToggleUserActive(int userId)
        {
            var username = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _Mediator.Send(new ToggleUserActiveQuery(userId, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);
            return Ok(objdata);
        }

        // ==================== GET ROLE TEMPLATES (Authenticated) ====================
        [Authorize]
        [HttpGet]
        [Route("GetRoleTemplates")]
        public async Task<IActionResult> GetRoleTemplates()
        {
            var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int? parentUserId = string.IsNullOrEmpty(userIdClaim) ? null : int.Parse(userIdClaim);

            var response = await _Mediator.Send(new GetRoleTemplatesQuery(parentUserId));
            if (response == null) return NotFound();

            return Ok(response);
        }

        // ==================== GET MY SHOPS (PrimaryCustomer only) ====================
        [Authorize(Roles = "PrimaryCustomer")]
        [HttpGet]
        [Route("GetMyShops")]
        public async Task<IActionResult> GetMyShops()
        {
            var username = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _Mediator.Send(new GetShopsByParentQuery(username));
            if (response == null) return NotFound();

            return Ok(response);
        }

        // ==================== GET ACTIVITY LOGS (Authenticated) ====================
        [Authorize]
        [HttpGet("GetActivityLogs")]
        public async Task<IActionResult> GetActivityLogs([FromQuery] int? userId, [FromQuery] string? module, [FromQuery] int? days)
        {
            var userRole = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
            var currentUserIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(currentUserIdClaim) || !int.TryParse(currentUserIdClaim, out int currentUserId))
                return Unauthorized();

            // Security: If not Developer, force filter by currentUserId (which shows own + staff logs in Audit repository)
            int? filterUserId = userId;
            if (userRole != "Developer")
            {
                filterUserId = currentUserId;
            }

            var response = await _Mediator.Send(new GetActivityLogsQuery(filterUserId, module, days));
            if (response == null) return NotFound();

            return Ok(response);
        }
        [Authorize(Roles = "Developer")]
        [HttpGet("GetAllUsersDetailed")]
        public async Task<IActionResult> GetAllUsersDetailed()
        {
            var email = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;
            if (email != "developer@shopmanagement.com")
            {
                return Unauthorized(new Response<string> { isSuccess = false, message = "Access restricted to master developer only." });
            }

            var res = await _Mediator.Send(new GetDeveloperAllUsersQuery());
            if (res.isSuccess) return Ok(res);
            return BadRequest(res);
        }
    }
}
