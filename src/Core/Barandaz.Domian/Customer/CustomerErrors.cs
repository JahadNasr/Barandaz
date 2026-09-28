using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer
{
    public static class CustomerErrors
    {
        public static Error NotInPendingStatusError(long id ,long userId)
            => Error.Create(
                code: "Customer.NotInPendingStatus",
                message: "فقط کاربران در انتظار تایید قابل نایید یا رد هستند.",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });
    }
}
