using FluentValidation;

namespace Barandaz.Application.Transactions.Purchase.CreatePurchaseRequest
{
    public class CreatePurchaseRequestCommandValidator : AbstractValidator<CreatePurchaseRequestCommand>
    {
        public CreatePurchaseRequestCommandValidator()
        {
            RuleFor(x => x.OfferingId)
                .NotEmpty().WithMessage("شناسه عرضه نامعتبر است.");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("شناسه کاربر نامعتبر است.");

            RuleFor(x => x.BrokerId)
                .NotEmpty().WithMessage("انتخاب کارگزار برای ثبت درخواست خرید الزامی است.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("مقدار درخواست خرید باید بزرگ‌تر از صفر باشد.");
        }
    }
}
