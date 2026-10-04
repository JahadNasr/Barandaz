using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.JwtService
{
    public static class JwtErrors
    {
        public static Error RefreshTokenIsNotExpiredError(long userId)
            => Error.Create(
                code: "User.RefreshTokenIsNotExpiredError",
                message: "رفرش توکن هنوز منقضی نشده است.",
                details: new Dictionary<string, object>
                {
                    ["UserId"] = userId;
                });
    }
}
