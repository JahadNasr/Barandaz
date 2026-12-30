using Barandaz.Domian.Broker;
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
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("نام نمیتواند خالی باشد");
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("نام خانوادگی نمیتواند خالی باشد");
            RuleFor(x => x.FatherName)
                .NotEmpty().WithMessage("نام پدر نمیتواند خالی باشد");
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("شماره تلفن نمیتواند خالی باشد");
            // تلفن ثابت اختیاری است — فقط در صورت ارسال، فرمت آن بررسی می‌شود
            RuleFor(x => x.LandlinePhone)
                .Matches(@"^0\d{9,10}$").WithMessage("فرمت تلفن ثابت معتبر نیست (مثال: 02112345678).")
                .When(x => !string.IsNullOrWhiteSpace(x.LandlinePhone));
            RuleFor(x => x.NationalCode)
                .NotEmpty().WithMessage("کد ملی نمیتواند خالی باشد");
            RuleFor(x => x.BrokerAddress)
                .NotEmpty().WithMessage("ادرس نمیتواند خالی باشد");
            RuleFor(x => x.BrokerProvince)
                .NotEmpty().WithMessage("استان نمیتواند خالی باشد");
            RuleFor(x => x.BrokerCity)
                .NotEmpty().WithMessage("شهر نمیتواند خالی باشد");

            // اگر شخص حقوقی است، اطلاعات شرکت الزامی است
            RuleFor(x => x.CompanyName)
                .NotEmpty().WithMessage("برای شخص حقوقی، نام شرکت الزامی است.")
                .When(x => x.status == BrokerNatualStatus.Legal);

            RuleFor(x => x.CompanyRegisterNumber)
                .NotEmpty().WithMessage("برای شخص حقوقی، شماره ثبت شرکت الزامی است.")
                .When(x => x.status == BrokerNatualStatus.Legal);

            RuleFor(x => x.CompanyNationalId)
                .NotEmpty().WithMessage("برای شخص حقوقی، شناسه ملی شرکت الزامی است.")
                .When(x => x.status == BrokerNatualStatus.Legal);
        }
    }
}
