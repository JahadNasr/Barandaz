using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Commands.CreateOffering
{
    public class CreateOfferingCommandValidator : AbstractValidator<CreateOfferingCommand>
    {
        public CreateOfferingCommandValidator()
        {
            RuleFor(x => x.BrokerId).GreaterThan(0).WithMessage("کد کارگزار نمیتواند صفر باشد");
            RuleFor(x => x.ProductTypeName).NotEmpty().WithMessage("نام محصول نمیتواند صفر باشد");
            RuleFor(x => x.BasePrice).GreaterThan(0).WithMessage("قبمت واحد نمیتواند صفر باشد");
            RuleFor(x => x.MinOrderQuantity).GreaterThan(0).WithMessage("حداقل سفارش نمیتواند صفر باشد");
           
        }
    }
}
