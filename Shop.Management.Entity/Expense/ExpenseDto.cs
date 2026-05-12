using System;

namespace Shop.Management.Entity.Expense
{
    public class ExpenseDto
    {
        public int expenseId { get; set; }
        public string description { get; set; } = null!;
        public decimal amount { get; set; }
        public DateTime date { get; set; }
        public string category { get; set; } = null!;
        public int shopId { get; set; }
        public string paymentMode { get; set; } = "Cash";
        public string? referenceNumber { get; set; }
        public string? createdBy { get; set; }
        public DateTime createdDate { get; set; }
    }
}
