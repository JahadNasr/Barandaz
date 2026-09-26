using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.User
{
    public static class UserErrors
    {
        public static Error NullOtpError(long userId)
            => Error.Create(
                code: "Order.NotFound",
                message: "کد OTP وجود ندارد.",
                details: new Dictionary<string, object>
                {
                    ["UserId"] = userId
                });
        
        public static Error InvalidOtpError(long userId)
            => Error.Create(
                code: "Order.NotFound",
                message: "کد OTP نامعتبر یا منقضی شده است.",
                details: new Dictionary<string, object>
                {
                    ["UserId"] = userId
                });
        
        public static Error NotInPendingStatusError(long userId)
            => Error.Create(
                code: "Order.NotFound",
                message: "فقط کاربران در انتظار تایید قابل تایید هستند.",
                details: new Dictionary<string, object>
                {
                    ["UserId"] = userId
                });
    }
}
