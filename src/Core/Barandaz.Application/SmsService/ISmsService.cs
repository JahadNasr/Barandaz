using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.SmsService
{
    public interface ISmsService
    {
        Task<Result> SendOtpAsync(string phoneNumber , string code);
    }
}
