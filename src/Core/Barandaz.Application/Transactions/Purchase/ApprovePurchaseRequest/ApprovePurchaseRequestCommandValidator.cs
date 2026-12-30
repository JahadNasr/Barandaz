using FluentValidation;

namespace Barandaz.Application.Transactions.Purchase.ApprovePurchaseRequest
{
    public class ApprovePurchaseRequestCommandValidator : AbstractValidator<ApprovePurchaseRequestCommand>
    {
        public ApprovePurchaseRequestCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("شناسه کاربر نامعتبر است.");

            RuleFor(x => x.TransactionId)
                .NotEmpty().WithMessage("شناسه معامله نامعتبر است.");
        }
    }
}
