using System;
using System.Collections.Generic;

namespace Shop.Management.Entity.Bill
{
    public class BillDto
    {
        public int billId { get; set; }
        public string billNumber { get; set; } = null!;
        public DateTime date { get; set; }
        public int shopId { get; set; }
        public int? customerId { get; set; }
        public string? customerName { get; set; }
        public string? customerPhone { get; set; }
        public decimal subTotal { get; set; }
        public decimal discountAmount { get; set; }
        public decimal totalTaxAmount { get; set; }
        public decimal cgst { get; set; }
        public decimal sgst { get; set; }
        public decimal igst { get; set; }
        public decimal finalAmount { get; set; }
        public string paymentMethod { get; set; } = null!;
        public string paymentStatus { get; set; } = "Paid";
        public decimal receivedAmount { get; set; }
        public decimal balanceAmount { get; set; }
        public string? createdBy { get; set; }
        public DateTime createdDate { get; set; }

        public List<BillItemDto> billItems { get; set; } = new List<BillItemDto>();
    }

    public class BillItemDto
    {
        public int billItemId { get; set; }
        public int billId { get; set; }
        public int productId { get; set; }
        public string? productName { get; set; } // For display
        public decimal quantity { get; set; }
        public decimal unitPrice { get; set; }
        public decimal gstPercentage { get; set; }
        public decimal gstAmount { get; set; }
        public decimal discountPercentage { get; set; }
        public decimal discountAmount { get; set; }
        public decimal totalPrice { get; set; }
    }
}
