using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.ShopTypeHendler;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ShopType;

namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopTypeController : ControllerBase
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;

        public ShopTypeController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        [Route("Save")]
        public async Task<IActionResult> SaveShopType([FromBody] ShopTypeDto _shopTypeDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;

            var response = await _Mediator.Send(new SaveShopTypeQuery(_shopTypeDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllShopType()
        {
            var response = await _Mediator.Send(new GetAllShopTypeQuery());
            if (response == null)
                return NotFound();

            Response<List<ShopTypeDto>> ObjData = _mapper.Map<Response<List<ShopTypeDto>>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<List<ShopTypeDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<List<ShopTypeDto>>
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
        public async Task<IActionResult> GetByIdShopType(int Id)
        {
            var response = await _Mediator.Send(new GetByIdShopTypeQuery(Id));
            if (response == null)
                return NotFound();

            Response<ShopTypeDto> ObjData = _mapper.Map<Response<ShopTypeDto>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<ShopTypeDto>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<ShopTypeDto>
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
        public async Task<IActionResult> UpdateShopType([FromBody] ShopTypeDto _shopTypeDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new UpdateShopTypeQuery(_shopTypeDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        [Route("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultipleShopTypes([FromBody] List<int> ids)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new DeleteMultipleShopTypesQuery(ids, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }
    
        [HttpPost]
        [Route("Delete")]
        public async Task<IActionResult> DeleteShopType(int Id)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new DeleteShopTypeQuery(Id, username));
            if (response == null)
                return NotFound();
    
            Response<string> objdata = _mapper.Map<Response<string>>(response);
    
            return Ok(objdata);
        }
    }
}
