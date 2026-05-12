using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Management.API.Configuration.ProductHendler;
using Shop.Management.Entity.Product;
namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator; // Lowercase 'm' for private fields
        private readonly IMapper _mapper;

        public ProductController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        

        [HttpPost("SaveProduct")]
        public async Task<IActionResult> SaveProduct([FromBody] ProductDto productData)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new SaveProductQuery(productData, username));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProductsQuery()
        {
            var response = await _mediator.Send(new GetAllProductsQuery());
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        //[HttpGet("GetAll")]
        //public async Task<IActionResult> GetAllActiveProducts()
        //{
        //    var response = await _mediator.Send(new GetAllActiveProductsQuery());
        //    return Ok(response);
        //}

        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var response = await _mediator.Send(new GetByIdProductQuery(id));
            if (response == null) return NotFound();
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductDto productData)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new UpdateProductQuery(productData, username));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }


        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new DeleteProductQuery(id, username));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultipleProducts([FromBody] List<int> ids)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
            var response = await _mediator.Send(new DeleteMultipleProductsQuery(ids, username));
            if (!response.isSuccess && response.code != "PartialSuccess") return BadRequest(response);
            return Ok(response);
        }
    }
}
