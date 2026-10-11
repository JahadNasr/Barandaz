using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.SetBankAccount
{
    public class SetBankAccountCommandValidator : AbstractValidator<SetBankAccountCommand>
    {
        public SetBankAccountCommandValidator()
        {
            RuleFor(x => x.ShebaNumber)
                .NotEmpty().WithMessage("شماره شبا نمیتواند خالی باشد")
                .NotNull().WithMessage("شماره شبا نمیتواند خالی باشد");

            RuleFor(x => x.CardNumber)
                .NotEmpty().WithMessage("شماره کارت نمیتواند خالی باشد")
                .NotNull().WithMessage("شماره کارت نمیتواند خالی باشد");

            RuleFor(x => x.AccountHolderName)
                .NotEmpty().WithMessage("نام صاحب حساب نمیتواند خالی باشد")
                .NotNull().WithMessage("نام صاحب حساب نمیتواند خالی باشد");
        }
    }
}
