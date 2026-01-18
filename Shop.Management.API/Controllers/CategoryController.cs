using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.CategoryHandler;
using Shop.Management.Entity.Category;
using Shop.Management.Repository.Category;
using System.Security.Claims;

namespace Shop.Management.API.Controllers
{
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

        private string GetCurrentUsername() =>
            User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value ?? "System";

        [HttpPost("Save")]
        public async Task<IActionResult> SaveCategory([FromBody] CategoryDto categoryData)
        {
            var username = GetCurrentUsername();
            // Changed to 'Command' since it changes state
            var response = await _mediator.Send(new SaveCategoryQuery(categoryData, username));
            return Ok(response);
        }

        [HttpGet("GetAllActive")]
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

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var response = await _mediator.Send(new GetCategoryByIdQuery(id));
            if (response == null) return NotFound();
            return Ok(response);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateCategory([FromBody] CategoryDto categoryData)
        {
            var username = GetCurrentUsername();
            var response = await _mediator.Send(new UpdateCategoryQuery(categoryData, username));
            return Ok(response);
        }

        [HttpDelete("Delete/{id}")] 
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var username = GetCurrentUsername();
            var response = await _mediator.Send(new DeleteCategoryQuery(id, username));
            return Ok(response);
        }
    }
}