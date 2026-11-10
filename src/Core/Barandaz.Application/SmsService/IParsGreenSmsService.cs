using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.SmsService
{
    public interface IParsGreenSmsService
    {
        Task<Result<string?>> SendOtpAsync(
            string mobile,
            string otpCode,
            CancellationToken cancellationToken = default);
    }
}
