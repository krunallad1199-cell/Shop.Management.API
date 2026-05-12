using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.SupplierHendler;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Supplier;

namespace Shop.Management.API.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;

        public SupplierController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        [Route("Save")]
        public async Task<IActionResult> SaveSupplier([FromBody] SupplierDto _supplierDto)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;

            var response = await _Mediator.Send(new SaveSupplierQuery(_supplierDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllSupplier()
        {
            var response = await _Mediator.Send(new GetAllSupplierQuery());
            if (response == null)
                return NotFound();

            Response<List<SupplierDto>> ObjData = _mapper.Map<Response<List<SupplierDto>>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<List<SupplierDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<List<SupplierDto>>
            {
                isSuccess = ObjData.isSuccess,
                code = ObjData.code,
                message = ObjData.message,
                data = ObjData.data
            });
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetById")]
        public async Task<IActionResult> GetByIdSupplier(int Id)
        {
            var response = await _Mediator.Send(new GetByIdSupplierQuery(Id));
            if (response == null)
                return NotFound();

            Response<SupplierDto> ObjData = _mapper.Map<Response<SupplierDto>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<SupplierDto>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<SupplierDto>
            {
                isSuccess = ObjData.isSuccess,
                code = ObjData.code,
                message = ObjData.message,
                data = ObjData.data
            });
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowUpdate)]
        [Route("Update")]
        public async Task<IActionResult> UpdateSupplier([FromBody] SupplierDto _supplierDto)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _Mediator.Send(new UpdateSupplierQuery(_supplierDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        [Route("Delete")]
        public async Task<IActionResult> DeleteSupplier(int Id)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _Mediator.Send(new DeleteSupplierQuery(Id, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

    }
}
