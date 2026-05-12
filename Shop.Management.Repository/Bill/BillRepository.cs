using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Management.DBContext.Models;
using Shop.Management.Entity.Comman_Respons;
using Shop.Management.Entity.Bill;
using Shop.Management.Entity.Expense;

namespace Shop.Management.Repository.Bill
{
    public class BillRepository : IBillRepository, IBill
    {
        private readonly AppDbContext _context;
        private readonly ILogger _logger;

        public BillRepository(AppDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Response<string>> SaveBill(BillDto _billDto, string username)
        {
            Response<string> res = new();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (_billDto == null || _billDto.billItems.Count == 0)
                {
                    res.isSuccess = false;
                    res.message = "No items in bill";
                    return res;
                }

                // 1. Create Bill Header
                var bill = new DBContext.Models.Bill
                {
                    BillNumber = _billDto.billNumber ?? $"INV-{DateTime.Now:yyyyMMddHHmmss}",
                    Date = DateTime.Now,
                    ShopId = _billDto.shopId,
                    CustomerId = _billDto.customerId,
                    CustomerName = _billDto.customerName,
                    CustomerPhone = _billDto.customerPhone,
                    SubTotal = _billDto.subTotal,
                    DiscountAmount = _billDto.discountAmount,
                    TotalTaxAmount = _billDto.totalTaxAmount,
                    CGST = _billDto.cgst,
                    SGST = _billDto.sgst,
                    IGST = _billDto.igst,
                    FinalAmount = _billDto.finalAmount,
                    PaymentMethod = _billDto.paymentMethod,
                    PaymentStatus = _billDto.paymentStatus,
                    ReceivedAmount = _billDto.receivedAmount,
                    BalanceAmount = _billDto.balanceAmount,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now
                };

                _context.Bills.Add(bill);
                await _context.SaveChangesAsync(); // Save to get BillId

                // 2. Add Items & Update Stock
                foreach (var item in _billDto.billItems)
                {
                    var product = await _context.Products.FindAsync(item.productId);
                    if (product == null)
                    {
                        await transaction.RollbackAsync();
                        res.isSuccess = false;
                        res.message = $"Product with ID {item.productId} not found";
                        return res;
                    }

                    if (product.StockQty < item.quantity)
                    {
                        await transaction.RollbackAsync();
                        res.isSuccess = false;
                        res.message = $"Insufficient stock for {product.ProductName}. Available: {product.StockQty}";
                        return res;
                    }

                    // Deduct Stock
                    product.StockQty -= (int)item.quantity;

                    var billItem = new DBContext.Models.BillItem
                    {
                        BillId = bill.BillId,
                        ProductId = item.productId,
                        Quantity = item.quantity,
                        UnitPrice = item.unitPrice,
                        GSTPercentage = item.gstPercentage,
                        GSTAmount = item.gstAmount,
                        DiscountPercentage = item.discountPercentage,
                        DiscountAmount = item.discountAmount,
                        TotalPrice = item.totalPrice
                    };
                    _context.BillItems.Add(billItem);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                res.isSuccess = true;
                res.message = "Bill generated successfully";
                res.data = bill.BillId.ToString();
                return res;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error saving bill");
                res.isSuccess = false;
                res.message = "Internal server error while saving bill";
                return res;
            }
        }

        public async Task<Response<List<BillDto>>> GetBillHistory(int shopId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var query = _context.Bills.Where(b => b.ShopId == shopId);
                
                if (fromDate.HasValue) query = query.Where(b => b.Date >= fromDate.Value);
                if (toDate.HasValue) query = query.Where(b => b.Date <= toDate.Value);

                var bills = await query.OrderByDescending(b => b.Date)
                    .Select(b => new BillDto
                    {
                        billId = b.BillId,
                        billNumber = b.BillNumber,
                        date = b.Date,
                        customerName = b.CustomerName,
                        finalAmount = b.FinalAmount,
                        paymentStatus = b.PaymentStatus
                    }).ToListAsync();

                return new Response<List<BillDto>> { isSuccess = true, data = bills };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching bill history");
                return new Response<List<BillDto>> { isSuccess = false, message = ex.Message };
            }
        }

        public async Task<Response<BillDto>> GetBillById(int billId)
        {
            try
            {
                var bill = await _context.Bills
                    .Include(b => b.BillItems)
                    .ThenInclude(bi => bi.Product)
                    .FirstOrDefaultAsync(b => b.BillId == billId);

                if (bill == null) return new Response<BillDto> { isSuccess = false, message = "Bill not found" };

                var dto = new BillDto
                {
                    billId = bill.BillId,
                    billNumber = bill.BillNumber,
                    date = bill.Date,
                    customerName = bill.CustomerName,
                    customerPhone = bill.CustomerPhone,
                    subTotal = bill.SubTotal,
                    discountAmount = bill.DiscountAmount,
                    totalTaxAmount = bill.TotalTaxAmount,
                    cgst = bill.CGST,
                    sgst = bill.SGST,
                    igst = bill.IGST,
                    finalAmount = bill.FinalAmount,
                    paymentMethod = bill.PaymentMethod,
                    paymentStatus = bill.PaymentStatus,
                    billItems = bill.BillItems.Select(bi => new BillItemDto
                    {
                        productId = bi.ProductId,
                        productName = bi.Product.ProductName,
                        quantity = bi.Quantity,
                        unitPrice = bi.UnitPrice,
                        gstAmount = bi.GSTAmount,
                        totalPrice = bi.TotalPrice
                    }).ToList()
                };

                return new Response<BillDto> { isSuccess = true, data = dto };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching bill details");
                return new Response<BillDto> { isSuccess = false, message = ex.Message };
            }
        }

        public async Task<Response<string>> SaveExpense(ExpenseDto _expenseDto, string username)
        {
            try
            {
                var expense = new DBContext.Models.Expense
                {
                    Description = _expenseDto.description,
                    Amount = _expenseDto.amount,
                    Date = _expenseDto.date == default ? DateTime.Now : _expenseDto.date,
                    Category = _expenseDto.category,
                    ShopId = _expenseDto.shopId,
                    PaymentMode = _expenseDto.paymentMode,
                    ReferenceNumber = _expenseDto.referenceNumber,
                    CreatedBy = username,
                    CreatedDate = DateTime.Now
                };

                _context.Expenses.Add(expense);
                await _context.SaveChangesAsync();

                return new Response<string> { isSuccess = true, message = "Expense saved successfully" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving expense");
                return new Response<string> { isSuccess = false, message = ex.Message };
            }
        }

        public async Task<Response<List<ExpenseDto>>> GetExpenses(int shopId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var query = _context.Expenses.Where(e => e.ShopId == shopId);
                if (fromDate.HasValue) query = query.Where(e => e.Date >= fromDate.Value);
                if (toDate.HasValue) query = query.Where(e => e.Date <= toDate.Value);

                var expenses = await query.Select(e => new ExpenseDto
                {
                    expenseId = e.ExpenseId,
                    description = e.Description,
                    amount = e.Amount,
                    date = e.Date,
                    category = e.Category,
                    paymentMode = e.PaymentMode
                }).ToListAsync();

                return new Response<List<ExpenseDto>> { isSuccess = true, data = expenses };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching expenses");
                return new Response<List<ExpenseDto>> { isSuccess = false, message = ex.Message };
            }
        }

        public async Task<Response<object>> GetFinanceSummary(int shopId, int month, int year)
        {
            try
            {
                var totalSales = await _context.Bills
                    .Where(b => b.ShopId == shopId && b.Date.Month == month && b.Date.Year == year)
                    .SumAsync(b => b.FinalAmount);

                var totalExpenses = await _context.Expenses
                    .Where(e => e.ShopId == shopId && e.Date.Month == month && e.Date.Year == year)
                    .SumAsync(e => e.Amount);

                return new Response<object>
                {
                    isSuccess = true,
                    data = new
                    {
                        totalRevenue = totalSales,
                        totalExpenses = totalExpenses,
                        netProfit = totalSales - totalExpenses
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating finance summary");
                return new Response<object> { isSuccess = false, message = ex.Message };
            }
        }
    }
}
