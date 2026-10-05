using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.RegisterCustomer
{
    public class RegisterCustomerCommandValidator : AbstractValidator<RegisterCustomerCommand>
    {
        public RegisterCustomerCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("نام نمیتواند خالی باشد")
                .NotNull().WithMessage("نام نمیتواند خالی باشد");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("نام خانوادگی نمیتواند خالی باشد")
                .NotNull().WithMessage("نام خانوادگی نمیتواند خالی باشد");

            RuleFor(x => x.NationalCode)
                .NotEmpty().WithMessage("کد ملی نمیتواند خالی باشد")
                .NotNull().WithMessage("کد ملی نمیتواند خالی باشد");
        }
    }
}
