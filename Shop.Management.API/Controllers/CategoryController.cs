using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Shop.Management.API.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _Mediator;
        private readonly IMapper _mapper;

        public CategoryController(IMediator Mediator, IMapper mapper)
        {
            _Mediator = Mediator;
            _mapper = mapper;
        }

        //[HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowInsert)]
        //[Route("Save")]
        //public async Task<IActionResult> SaveCollector([FromBody] CollectorData _collectorData)
        //{
        //    var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault();

        //    var response = await _Mediator.Send(new SaveCollectorQuery(_collectorData,username));
        //    if(response == null)
        //        return NotFound();

        //    Response<string> objdata = _mapper.Map<Response<string>>(response);

        //    return Ok(objdata);
        //}

        //[HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        //[Route("GetAllActive")]
        //public async Task<IActionResult> GetAllActiveCollector()
        //{
        //    var response = await _Mediator.Send(new GetAllActiveCollectorQuery());
        //    if (response == null)
        //        return NotFound();

        //    Response<List<CollectorData>> ObjData = _mapper.Map<Response<List<CollectorData>>>(response);

        //    if (ObjData.isSuccess == false)
        //        return Ok(new Response<List<CollectorData>>{ 
        //            isSuccess = ObjData.isSuccess,
        //            code = ObjData.code,
        //            message = ObjData.message,
        //        });

        //    return Ok(new Response<List<CollectorData>>
        //    {
        //        isSuccess = ObjData.isSuccess,
        //        code = ObjData.code,
        //        message = ObjData.message,
        //        data = ObjData.data
        //    });
        //}

        //[HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        //[Route("GetAll")]
        //public async Task<IActionResult> GetAllCollector()
        //{
        //    var response = await _Mediator.Send(new GetAllCollectorQuery());
        //    if (response == null)
        //        return NotFound();

        //    Response<List<CollectorData>> ObjData = _mapper.Map<Response<List<CollectorData>>>(response);

        //    if (ObjData.isSuccess == false)
        //        return Ok(new Response<List<CollectorData>>
        //        {
        //            isSuccess = ObjData.isSuccess,
        //            code = ObjData.code,
        //            message = ObjData.message,
        //        });

        //    return Ok(new Response<List<CollectorData>>
        //    {
        //        isSuccess = ObjData.isSuccess,
        //        code = ObjData.code,
        //        message = ObjData.message,
        //        data=ObjData.data
        //    });
        //}

        //[HttpGet]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowView)]
        //[Route("GetById")]
        //public async Task<IActionResult> GetByIdCollector(int CollectorId)
        //{
        //    var response = await _Mediator.Send(new GetByIdCollectorQuery(CollectorId));
        //    if (response == null)
        //        return NotFound();

        //    Response<CollectorData> ObjData = _mapper.Map<Response<CollectorData>>(response);

        //    if (ObjData.isSuccess == false)
        //        return Ok(new Response<CollectorData>
        //        {
        //            isSuccess = ObjData.isSuccess,
        //            code = ObjData.code,
        //            message = ObjData.message,
        //        });

        //    return Ok(new Response<CollectorData>
        //    {
        //        isSuccess = ObjData.isSuccess,
        //        code = ObjData.code,
        //        message = ObjData.message,
        //        data = ObjData.data
        //    });
        //}

        //[HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowUpdate)]
        //[Route("Update")]
        //public async Task<IActionResult> UpdateCollector([FromBody] CollectorData _collectorData)
        //{
        //    var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault();
        //    var response = await _Mediator.Send(new UpdateCollectorQuery(_collectorData, username));
        //    if (response == null)
        //        return NotFound();

        //    Response<string> objdata = _mapper.Map<Response<string>>(response);

        //    return Ok(objdata);
        //}

        //[HttpPost]
        //[AuthActionFilter(Module = "Collector", PermissionType = UserPermissionType.AllowDelete)]
        //[Route("Delete")]
        //public async Task<IActionResult> DeleteCollector(int collectorId)
        //{
        //    var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault();
        //    var response = await _Mediator.Send(new DeleteCollectorQuery(collectorId,username));
        //    if (response == null)
        //        return NotFound();

        //    Response<string> objdata = _mapper.Map<Response<string>>(response);

        //    return Ok(objdata);
        //}
    }
}
