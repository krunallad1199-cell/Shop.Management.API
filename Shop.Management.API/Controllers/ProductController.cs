using AutoMapper;
using MediatR;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.Entity.Product;
using Shop.Management.API.Configuration.ProductHendler;
namespace Shop.Management.API.Controllers
{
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

        

        [HttpPost("Save")]
        public async Task<IActionResult> SaveProduct([FromBody] ProductDto productData)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault();
            var response = await _mediator.Send(new SaveProductQuery(productData, username));
            return Ok(response);
        }

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProductsQuery()
        {
            var response = await _mediator.Send(new GetAllProductsQuery());
            return Ok(response);
        }

        //[HttpGet("GetAll")]
        //public async Task<IActionResult> GetAllActiveProducts()
        //{
        //    var response = await _mediator.Send(new GetAllActiveProductsQuery());
        //    return Ok(response);
        //}

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var response = await _mediator.Send(new GetByIdProductQuery(id));
            if (response == null) return NotFound();
            return Ok(response);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductDto productData)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault();
            var response = await _mediator.Send(new UpdateProductQuery(productData, username));
            return Ok(response);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var username = HttpContext.User.Claims.Select(x => x.Value).FirstOrDefault();
            var response = await _mediator.Send(new DeleteProductQuery(id, username));
            return Ok(response);
        }
    }
}
