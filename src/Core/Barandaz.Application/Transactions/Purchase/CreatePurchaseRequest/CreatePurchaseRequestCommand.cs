using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.CreatePurchaseRequest
{
    /// <summary>
    /// مرحله ۱ خرید دو مرحله‌ای (BPMN):
    /// خریدار درخواست خرید را همراه با انتخاب کارگزار خود ثبت می‌کند.
    /// تأیید نهایی و قفل اعتبار در مرحله ۲ توسط کارگزار انجام می‌شود.
    /// </summary>
    public class CreatePurchaseRequestCommand : IRequest<Result<CreatePurchaseRequestResultDto>>
    {
        public string OfferingId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;   // شناسه کاربر خریدار
        public string BrokerId { get; set; } = string.Empty; // کارگزار انتخابی خریدار
        public decimal Quantity { get; set; }
    }
}
