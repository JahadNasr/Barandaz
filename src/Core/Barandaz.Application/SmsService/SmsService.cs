using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.SmsService
{
    internal class SmsService : ISmsService
    {
        public async Task<Result> SendOtpAsync(string phoneNumber, string code)
        {
            return Result.Success();
        }
    }
}
