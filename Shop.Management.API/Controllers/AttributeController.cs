using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.AttributeHendler;
using Shop.Management.Entity.Attribute;
using Shop.Management.Entity.Comman_Respons;



namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttributeController : ControllerBase
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;
        public AttributeController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        [Route("Save")]
        public async Task<IActionResult> SaveAttribute([FromBody] AttributeDto _AttributeDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;

            var response = await _Mediator.Send(new SaveAttributeQuery(_AttributeDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllAttribute()
        {
            var response = await _Mediator.Send(new GetAllAttributeQuery());
            if (response == null)
                return NotFound();

            Response<List<AttributeDto>> ObjData = _mapper.Map<Response<List<AttributeDto>>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<List<AttributeDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<List<AttributeDto>>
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
        public async Task<IActionResult> GetByIdAttribute(int Id)
        {
            var response = await _Mediator.Send(new GetByIdAttributeQuery(Id));
            if (response == null)
                return NotFound();

            Response<AttributeDto> ObjData = _mapper.Map<Response<AttributeDto>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<AttributeDto>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<AttributeDto>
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
        public async Task<IActionResult> UpdateAttribute([FromBody] AttributeDto _AttributeDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new UpdateAttributeQuery(_AttributeDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        [Route("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultipleAttributes([FromBody] List<int> ids)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new DeleteMultipleAttributesQuery(ids, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }
    }
}
