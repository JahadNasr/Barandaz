using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Broker
{
    public static class BrokerErrors
    {
        public static Error NotInPendingToSignStatusError(long id, long userId)
            => Error.Create(
                code: "Broker.NotInPendingToSignStatus",
                message: "قثط کارگزارانی که در حالت در انتظار امضای قرارداد هستند میتوانند قرارداد را امضا کنند ",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });
        
        public static Error NotInSignedStatusError(long id, long userId)
            => Error.Create(
                code: "Broker.NotInSignedStatus",
                message: "قثط کارگزارانی که در حالت در انتظار تایید امضا هستند میتوانند تایید یا رد شوند ",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });
    }
}
