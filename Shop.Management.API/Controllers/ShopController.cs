using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.ShopHendler;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Shop;

namespace Shop.Management.API.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {

        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;
        public ShopController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        [Route("Save")]
        public async Task<IActionResult> SaveShop([FromBody] ShopDto _shopDto)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;

            var response = await _Mediator.Send(new SaveShopQuery(_shopDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllShop()
        {
            var response = await _Mediator.Send(new GetAllShopQuery());
            if (response == null)
                return NotFound();

            Response<List<ShopDto>> ObjData = _mapper.Map<Response<List<ShopDto>>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<List<ShopDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<List<ShopDto>>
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
        public async Task<IActionResult> GetByIdShop(int Id)
        {
            var response = await _Mediator.Send(new GetByIdShopQuery(Id));
            if (response == null)
                return NotFound();

            Response<ShopDto> ObjData = _mapper.Map<Response<ShopDto>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<ShopDto>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<ShopDto>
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
        public async Task<IActionResult> UpdateShop([FromBody] ShopDto _shopDto)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _Mediator.Send(new UpdateShopQuery(_shopDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        [Route("Delete")]
        public async Task<IActionResult> DeleteShop(int Id)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _Mediator.Send(new DeleteShopQuery(Id, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        [Route("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultipleShops([FromBody] List<int> ids)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _Mediator.Send(new DeleteMultipleShopsQuery(ids, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

    }
}
