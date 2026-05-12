using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Bill;
using Shop.Management.Entity.Expense;

namespace Shop.Management.API.Configuration.BillHendler
{
    public record SaveBillQuery(BillDto _billDto, string username) : IRequest<Response<string>>;
    public record GetBillHistoryQuery(int shopId, DateTime? fromDate, DateTime? toDate) : IRequest<Response<List<BillDto>>>;
    public record GetBillByIdQuery(int billId) : IRequest<Response<BillDto>>;
    
    public record SaveExpenseQuery(ExpenseDto _expenseDto, string username) : IRequest<Response<string>>;
    public record GetExpensesQuery(int shopId, DateTime? fromDate, DateTime? toDate) : IRequest<Response<List<ExpenseDto>>>;
    
    public record GetFinanceSummaryQuery(int shopId, int month, int year) : IRequest<Response<object>>;
}
