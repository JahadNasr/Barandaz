using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Transactions.RegisterPurchase
{
    public sealed class RegisterPurchaseCommandValidator
      : AbstractValidator<RegisterPurchaseCommand>
    {
        public RegisterPurchaseCommandValidator()
        {
            RuleFor(x => x.OfferingId)
                .GreaterThan(0).WithMessage("OfferingId نامعتبر است.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("مقدار باید بزرگ‌تر از صفر باشد.");

            RuleFor(x => x.Currency)
                .NotEmpty()
                .MaximumLength(10).WithMessage("واحد پول نامعتبر است.");

            RuleFor(x => x.SettlementWindowDays)
                .GreaterThan(0).WithMessage("پنجره تسویه باید بزرگ‌تر از صفر باشد.");
        }
    }
}
