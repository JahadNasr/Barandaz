namespace Barandaz.Application.DTO.Transactions
{
    /// <summary>
    /// درخواست خرید / معامله — برای کارتابل کارگزار و «خریدهای من» مشتری
    /// </summary>
    public class PurchaseRequestDto
    {
        public string Id { get; set; } = string.Empty;
        public string OfferingId { get; set; } = string.Empty;
        public string? ProductName { get; set; }
        public string? SupplierName { get; set; }
        public string? BuyerName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string TrackingCode { get; set; } = string.Empty;
        public string? BrokerId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// نتیجه ثبت درخواست خرید توسط خریدار
    /// </summary>
    public class CreatePurchaseRequestResultDto
    {
        public string TransactionId { get; set; } = string.Empty;
        public string TrackingCode { get; set; } = string.Empty;
        public string OfferingId { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// نتیجه تأیید درخواست خرید توسط کارگزار (قفل اعتبار)
    /// </summary>
    public class ApprovePurchaseRequestResultDto
    {
        public string TransactionId { get; set; } = string.Empty;
        public string TrackingCode { get; set; } = string.Empty;
        public decimal LockedAmount { get; set; }
    }
}
