using Barandaz.Application.DTOs.Auth;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Auth.Commands.VerifyOtp
{
    public class VerifyOtpCommand : IRequest<Result<AuthResponseDto>>
    {
        public string PhoneNumber { get; set; }
        public string OtpCode { get; set; }
    }
}
