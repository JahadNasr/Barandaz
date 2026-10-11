using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.ApproveOffering
{
    public sealed class ApproveOfferingCommandValidator : AbstractValidator<ApproveOfferingCommand>
    {
        public ApproveOfferingCommandValidator()
        {
            RuleFor(x => x.OfferingId)
                .NotEmpty()
                .WithMessage("شناسه عرضه الزامی است.");

            RuleFor(x => x.BrokerId.Value)
                .GreaterThan(0)
                .When(x => x.BrokerId.Value != null)
                .WithMessage("شناسه کارگزار نامعتبر است.");
        }
    }
}
