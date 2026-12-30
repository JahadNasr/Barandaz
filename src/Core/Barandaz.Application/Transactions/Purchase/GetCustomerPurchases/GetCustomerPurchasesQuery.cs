using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.GetCustomerPurchases
{
    /// <summary>
    /// «خریدهای من» — درخواست‌های خرید ثبت‌شده توسط مشتری
    /// </summary>
    public class GetCustomerPurchasesQuery : IRequest<Result<List<PurchaseRequestDto>>>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
