using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Auth.Commands
{
    public static class AuthErrors
    {
        public static Error UserNotfoundedError()
            => Error.Create(
                code: "Auth.UserNotfoundedError",
                message: "کاربر پیدا نشد",
                details: new Dictionary<string, object>
                {
                    ["error"] = "User was not founded"
                });
    }
}
