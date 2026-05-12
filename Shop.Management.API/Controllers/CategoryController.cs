using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.CategoryHendler;
using Shop.Management.Entity.Category;


namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator; // Lowercase 'm' for private fields
        private readonly IMapper _mapper;

        public CategoryController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        

        [HttpPost("SaveCategory")]
        public async Task<IActionResult> SaveCategory([FromBody] CategoryDto categoryData)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new SaveCategoryQuery(categoryData, username));
            return Ok(response);
        }

        [HttpGet("GetAllActiveCategories")]
        public async Task<IActionResult> GetAllActiveCategories()
        {
            var response = await _mediator.Send(new GetAllActiveCategoriesQuery());
            return Ok(response);
        }

        //[HttpGet("GetAll")]
        //public async Task<IActionResult> GetAllCategories()
        //{
        //    var response = await _mediator.Send(new GetAllCategoriesQuery());
        //    return Ok(response);
        //}

        [HttpGet("GetCategoryById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var response = await _mediator.Send(new GetCategoryByIdQuery(id));
            if (response == null) return NotFound();
            return Ok(response);
        }

        [HttpGet("GetCategoryByShopTypeId/{shopTypeId}")]
        public async Task<IActionResult> GetCategoryByShopTypeId(int shopTypeId)
        {
            var response = await _mediator.Send(new GetCategoryByShopTypeIdQuery(shopTypeId));
            return Ok(response);
        }

        [HttpPost("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory([FromBody] CategoryDto categoryData)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new UpdateCategoryQuery(categoryData, username));
            return Ok(response);
        }

        [HttpPost("DeleteCategory")] 
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new DeleteCategoryQuery(id, username));
            return Ok(response);
        }

        [HttpPost("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultipleCategories([FromBody] List<int> ids)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new DeleteMultipleCategoriesQuery(ids, username));
            return Ok(response);
        }
    }
}