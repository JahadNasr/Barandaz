using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.SelectSupplierBeoker
{
    public class SelectSupplierBeokerCommandValidator : AbstractValidator<SelectSupplierBeokerCommand>
    {
        public SelectSupplierBeokerCommandValidator()
        {
            RuleFor(x => x.BrokerId)
                .GreaterThan(0).WithMessage("شناسه کارگزار نا معتبر است");

            RuleFor(x => x.OfferingId)
                .GreaterThan(0).WithMessage("شناسه عرضه نا معتبر است");
        }
    }
}
