using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Commands.RegisterBroker
{
    public class RegisterBrokerCommandValidator : AbstractValidator<RegisterBrokerCommand>
    {
        public RegisterBrokerCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("شناسه کاربری نا معتبر");
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("نام نمیتواند خالی باشد");
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("نام خانوادگی نمیتواند خالی باشد");
            RuleFor(x => x.FatherName)
                .NotEmpty().WithMessage("نام پدر نمیتواند خالی باشد");
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("شماره تلفن نمیتواند خالی باشد");
            RuleFor(x => x.LandlinePhone)
                .NotEmpty().WithMessage("شماره تلفن ثابت نمیتواند خالی باشد");
            RuleFor(x => x.NationalCode)
                .NotEmpty().WithMessage("کد ملی نمیتواند خالی باشد");
            RuleFor(x => x.BrokerAddress)
                .NotEmpty().WithMessage("ادرس نمیتواند خالی باشد");
            RuleFor(x => x.BrokerProvince)
                .NotEmpty().WithMessage("استان نمیتواند خالی باشد");
            RuleFor(x => x.BrokerCity)
                .NotEmpty().WithMessage("شهر نمیتواند خالی باشد");
        }
    }
}
