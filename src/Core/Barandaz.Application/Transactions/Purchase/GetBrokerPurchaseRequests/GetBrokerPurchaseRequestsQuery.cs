using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.GetBrokerPurchaseRequests
{
    /// <summary>
    /// کارتابل درخواست‌های خرید کارگزار
    /// </summary>
    public class GetBrokerPurchaseRequestsQuery : IRequest<Result<List<PurchaseRequestDto>>>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
