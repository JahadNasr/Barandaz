using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.RejectPurchaseRequest
{
    /// <summary>
    /// رد درخواست خرید توسط کارگزار — هیچ اعتباری قفل نمی‌شود.
    /// </summary>
    public class RejectPurchaseRequestCommand : IRequest<Result>
    {
        public string UserId { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
    }
}
