using Barandaz.Application.DTO.Transactions;
using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Transactions.Purchase.ApprovePurchaseRequest
{
    /// <summary>
    /// مرحله ۲ خرید: تأیید درخواست توسط کارگزار خریدار.
    /// تأیید کارگزار = قفل اعتبار او به مبلغ معامله + رزرو وزن + صدور کد رهگیری.
    /// </summary>
    public class ApprovePurchaseRequestCommand : IRequest<Result<ApprovePurchaseRequestResultDto>>
    {
        public string UserId { get; set; } = string.Empty;        // شناسه کاربر کارگزار
        public string TransactionId { get; set; } = string.Empty; // شناسه معامله
    }
}
