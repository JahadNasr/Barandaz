using FluentValidation;

namespace Barandaz.Application.Transactions.Purchase.RejectPurchaseRequest
{
    public class RejectPurchaseRequestCommandValidator : AbstractValidator<RejectPurchaseRequestCommand>
    {
        public RejectPurchaseRequestCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("شناسه کاربر نامعتبر است.");

            RuleFor(x => x.TransactionId)
                .NotEmpty().WithMessage("شناسه معامله نامعتبر است.");
        }
    }
}
