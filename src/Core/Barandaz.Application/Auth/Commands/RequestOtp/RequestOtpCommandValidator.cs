using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Auth.Commands.RequestOtp
{
    public class RequestOtpCommandValidator : AbstractValidator<RequestOtpCommand>
    {
        public RequestOtpCommandValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("شماره موبایل نمی‌تواند خالی باشد.")
                .Matches(@"^09[0-9]{9}$").WithMessage("فرمت شماره موبایل نامعتبر است.");
        }
    }
}
