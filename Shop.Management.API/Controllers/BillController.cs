using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Management.API.Configuration.BillHendler;
using Shop.Management.Entity.Bill;
using Shop.Management.Entity.Expense;

namespace Shop.Management.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("SaveBill")]
        public async Task<IActionResult> SaveBill([FromBody] BillDto billData)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "System";
            var response = await _mediator.Send(new SaveBillQuery(billData, username));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpGet("GetHistory/{shopId}")]
        public async Task<IActionResult> GetBillHistory(int shopId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var response = await _mediator.Send(new GetBillHistoryQuery(shopId, fromDate, toDate));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetBillById(int id)
        {
            var response = await _mediator.Send(new GetBillByIdQuery(id));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("SaveExpense")]
        public async Task<IActionResult> SaveExpense([FromBody] ExpenseDto expenseData)
        {
            var username = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "System";
            var response = await _mediator.Send(new SaveExpenseQuery(expenseData, username));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpGet("GetExpenses/{shopId}")]
        public async Task<IActionResult> GetExpenses(int shopId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var response = await _mediator.Send(new GetExpensesQuery(shopId, fromDate, toDate));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }

        [HttpGet("GetSummary/{shopId}")]
        public async Task<IActionResult> GetFinanceSummary(int shopId, [FromQuery] int month, [FromQuery] int year)
        {
            var response = await _mediator.Send(new GetFinanceSummaryQuery(shopId, month, year));
            if (!response.isSuccess) return BadRequest(response);
            return Ok(response);
        }
    }
}
