using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Bill;
using Shop.Management.Entity.Expense;

namespace Shop.Management.Repository.Bill
{
    public interface IBillRepository
    {
        Task<Response<string>> SaveBill(BillDto _billDto, string username);
        Task<Response<List<BillDto>>> GetBillHistory(int shopId, DateTime? fromDate, DateTime? toDate);
        Task<Response<BillDto>> GetBillById(int billId);
        
        Task<Response<string>> SaveExpense(ExpenseDto _expenseDto, string username);
        Task<Response<List<ExpenseDto>>> GetExpenses(int shopId, DateTime? fromDate, DateTime? toDate);
        
        Task<Response<object>> GetFinanceSummary(int shopId, int month, int year);
    }
}
