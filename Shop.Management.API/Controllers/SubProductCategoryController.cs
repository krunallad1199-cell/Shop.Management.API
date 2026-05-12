using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.SubProductCategoryHendler;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.SubProductCategory;

namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SubProductCategoryController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;

        public SubProductCategoryController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        [Route("Save")]
        public async Task<IActionResult> SaveSubProductCategory([FromBody] SubProductCategoryDto _subProductCategoryDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;

            var response = await _Mediator.Send(new SaveSubProductCategoryQuery(_subProductCategoryDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllSubProductCategory()
        {
            var response = await _Mediator.Send(new GetAllSubProductCategoryQuery());
            if (response == null)
                return NotFound();

            Response<List<SubProductCategoryDto>> ObjData = _mapper.Map<Response<List<SubProductCategoryDto>>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<List<SubProductCategoryDto>>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<List<SubProductCategoryDto>>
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
        public async Task<IActionResult> GetByIdSubProductCategory(int Id)
        {
            var response = await _Mediator.Send(new GetByIdSubProductCategoryQuery(Id));
            if (response == null)
                return NotFound();

            Response<SubProductCategoryDto> ObjData = _mapper.Map<Response<SubProductCategoryDto>>(response);

            if (ObjData.isSuccess == false)
                return Ok(new Response<SubProductCategoryDto>
                {
                    isSuccess = ObjData.isSuccess,
                    code = ObjData.code,
                    message = ObjData.message,
                });

            return Ok(new Response<SubProductCategoryDto>
            {
                isSuccess = ObjData.isSuccess,
                code = ObjData.code,
                message = ObjData.message,
                data = ObjData.data
            });
        }

        [HttpGet]
        [Route("GetByCategoryId/{categoryId}")]
        public async Task<IActionResult> GetByCategoryId(int categoryId)
        {
            var response = await _Mediator.Send(new GetSubProductCategoryByCategoryIdQuery(categoryId));
            if (response == null)
                return NotFound();

            return Ok(response);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowUpdate)]
        [Route("Update")]
        public async Task<IActionResult> UpdateSubProductCategory([FromBody] SubProductCategoryDto _subProductCategoryDto)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new UpdateSubProductCategoryQuery(_subProductCategoryDto, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

        [HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        [Route("Delete")]
        public async Task<IActionResult> DeleteSubProductCategory(int Id)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault() ?? string.Empty;
            var response = await _Mediator.Send(new DeleteSubProductCategoryQuery(Id, username));
            if (response == null)
                return NotFound();

            Response<string> objdata = _mapper.Map<Response<string>>(response);

            return Ok(objdata);
        }

    }
}
