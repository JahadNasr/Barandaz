using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.SupplyRequest
{
    public class SupplyReqestCommandValidator : AbstractValidator<SupplyRequestCommand>
    {
        public SupplyReqestCommandValidator()
        {
            RuleFor(x => x.Description)
                .NotNull().WithMessage("توضیحات نباید خالی باشد");

            RuleFor(x => x.Address)
                .NotNull().WithMessage("ادرس نباید خالی باشد");

            RuleFor(x => x.Items)
                .NotNull().WithMessage("هیچ محصولی برای عرضه انتخاب نششده است");
        }
    }
}
