using MediatR;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Bill;
using Shop.Management.Entity.Expense;

namespace Shop.Management.API.Configuration.BillHendler
{
    public class BillHendler : 
        IRequestHandler<SaveBillQuery, Response<string>>,
        IRequestHandler<GetBillHistoryQuery, Response<List<BillDto>>>,
        IRequestHandler<GetBillByIdQuery, Response<BillDto>>,
        IRequestHandler<SaveExpenseQuery, Response<string>>,
        IRequestHandler<GetExpensesQuery, Response<List<ExpenseDto>>>,
        IRequestHandler<GetFinanceSummaryQuery, Response<object>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public BillHendler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(SaveBillQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Bill.SaveBill(request._billDto, request.username);
        }

        public async Task<Response<List<BillDto>>> Handle(GetBillHistoryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Bill.GetBillHistory(request.shopId, request.fromDate, request.toDate);
        }

        public async Task<Response<BillDto>> Handle(GetBillByIdQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Bill.GetBillById(request.billId);
        }

        public async Task<Response<string>> Handle(SaveExpenseQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Bill.SaveExpense(request._expenseDto, request.username);
        }

        public async Task<Response<List<ExpenseDto>>> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Bill.GetExpenses(request.shopId, request.fromDate, request.toDate);
        }

        public async Task<Response<object>> Handle(GetFinanceSummaryQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Bill.GetFinanceSummary(request.shopId, request.month, request.year);
        }
    }
}
