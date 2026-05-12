using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.ShopTypeAttributeHendler;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopTypeAttribute;

namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopTypeAttributeController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;

        public ShopTypeAttributeController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        [Route("Save")]
        public async Task<IActionResult> SaveShopTypeAttribute([FromBody] ShopTypeAttributeDto _ShopTypeAttributeDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;

            var response = await _Mediator.Send(new SaveShopTypeAttributeQuery(_ShopTypeAttributeDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllShopTypeAttribute()
        {
            var response = await _Mediator.Send(new GetAllShopTypeAttributeQuery());
            if (response == null)
                return NotFound();

            Response<List<ShopTypeAttributeDto>> ObjData = _mapper.Map<Response<List<ShopTypeAttributeDto>>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<List<ShopTypeAttributeDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<List<ShopTypeAttributeDto>>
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
        public async Task<IActionResult> GetByIdShopTypeAttribute([FromQuery] int shopTypeId)
        {
            var response = await _Mediator.Send(new GetShopTypeAttributeByIdQuery(shopTypeId));
            if (response == null)
                return NotFound();

            Response<List<ShopTypeAttributeDto>> ObjData = _mapper.Map<Response<List<ShopTypeAttributeDto>>>(response);

            if (ObjData.isSuccess == false)
            {
                return Ok(new Response<List<ShopTypeAttributeDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });
            }

            return Ok(new Response<List<ShopTypeAttributeDto>>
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
        public async Task<IActionResult> UpdateShopTypeAttribute([FromBody] ShopTypeAttributeDto _ShopTypeAttributeDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new UpdateShopTypeAttributeQuery(_ShopTypeAttributeDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        [Route("Delete")]
        public async Task<IActionResult> DeleteShopTypeAttribute([FromQuery] int Id)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new DeleteShopTypeAttributeQuery(Id, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

    }

}
