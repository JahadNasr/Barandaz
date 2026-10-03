using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Auth.Commands.VerifyOtp
{
    public class VerifyOtpCommandValidator : AbstractValidator<VerifyOtpCommand>
    {
        public VerifyOtpCommandValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("شماره موبایل نمی‌تواند خالی باشد.")
                .Matches(@"^09[0-9]{9}$").WithMessage("فرمت شماره موبایل نامعتبر است.");

            RuleFor(x => x.OtpCode)
                .NotEmpty().WithMessage("کد OTP نمی‌تواند خالی باشد.")
                .Length(6).WithMessage("کد OTP باید ۶ رقمی باشد.")
                .Matches(@"^[0-9]{6}$").WithMessage("کد OTP فقط شامل اعداد است.");
        }
    }
}
