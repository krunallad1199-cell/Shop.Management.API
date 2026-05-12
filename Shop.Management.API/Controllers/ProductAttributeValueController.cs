using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.ProductAttributeValueHendler;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.ProductAttributeValue;

namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAttributeValueController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;

        public ProductAttributeValueController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        [Route("Save")]
        public async Task<IActionResult> SaveProductAttributeValue([FromBody] ProductAttributeValueDto _productAttributeValueDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;

            var response = await _Mediator.Send(new SaveProductAttributeValueQuery(_productAttributeValueDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllProductAttributeValue()
        {
            var response = await _Mediator.Send(new GetAllProductAttributeValueQuery());
            if (response == null)
                return NotFound();

            Response<List<ProductAttributeValueDto>> ObjData = _mapper.Map<Response<List<ProductAttributeValueDto>>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<List<ProductAttributeValueDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<List<ProductAttributeValueDto>>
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
        public async Task<IActionResult> GetByIdProductAttributeValue(int Id)
        {
            var response = await _Mediator.Send(new GetByIdProductAttributeValueQuery(Id));
            if (response == null)
                return NotFound();

            Response<ProductAttributeValueDto> ObjData = _mapper.Map<Response<ProductAttributeValueDto>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<ProductAttributeValueDto>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<ProductAttributeValueDto>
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
        public async Task<IActionResult> UpdateProductAttributeValue([FromBody] ProductAttributeValueDto _productAttributeValueDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new UpdateProductAttributeValueQuery(_productAttributeValueDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        [Route("Delete")]
        public async Task<IActionResult> DeleteProductAttributeValue(int Id)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new DeleteProductAttributeValueQuery(Id, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

    }
}
