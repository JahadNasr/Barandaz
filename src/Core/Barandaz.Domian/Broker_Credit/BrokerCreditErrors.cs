using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Validity
{
    public static class BrokerCreditErrors
    {
        public static Error InvalidIdError() =>
            Error.Create(
                code : "BrokerCredit.InvalidIdError", 
                message : "شناسه نا معتبر است" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Invlaid Id"
                }
            );

        public static Error InvalidBrokerIdError() =>
            Error.Create(
                code : "BrokerCredit.InvalidBrokerIdError" , 
                message : "شناسه کارگزار نا معتبر است" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Invlaid brokerId"
                }
            );

        public static Error InvalidCreditError() =>
            Error.Create(
                code : "BrokerCredit.InvalidCreditError", 
                message : "اعتبار نا معتبر است" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Invlaid credit"
                }
            );

        public static Error BrokerCreditInactiveError(long brokerCreditId , long brokerId) =>
            Error.Create(
                code : "BrokerCredit.BrokerCreditInactiveError", 
                message : "اعتبار کارگزار غیر فعال است." , 
                new Dictionary<string, object>
                {
                    ["BrokerId"] = brokerId,
                    ["BrokerCreditId"] = brokerCreditId
                }
            );

        public static Error InvalidAmonutError(long brokerCreditId , long brokerId) =>
            Error.Create(
                code : "BrokerCredit.InvalidAmonutError", 
                message : "مبلغ نامعتبر است." , 
                new Dictionary<string, object>
                {
                    ["BrokerId"] = brokerId,
                    ["BrokerCreditId"] = brokerCreditId
                }
            );

        public static Error DuplicateLockError(long brokerCreditId , long brokerId , long duplicatedSupplyId) =>
            Error.Create(
                code : "BrokerCredit.InvalidAmonutError", 
                message : "مبلغ نامعتبر است." , 
                new Dictionary<string, object>
                {
                    ["BrokerId"] = brokerId,
                    ["BrokerCreditId"] = brokerCreditId,
                    ["DuplicatedSupplyId"] = duplicatedSupplyId,
                }
            );

        public static Error InsufficientCreditError(long brokerCreditId , long brokerId) =>
            Error.Create(
                code : "BrokerCredit.InsufficientCreditError", 
                message : "اعتبار ناکافی" , 
                new Dictionary<string, object>
                {
                    ["BrokerId"] = brokerId,
                    ["BrokerCreditId"] = brokerCreditId,
                }
            );

        public static Error LockNotFoundError(long brokerCreditId , long brokerId) =>
            Error.Create(
                code : "BrokerCredit.LockNotFoundError", 
                message : "چنین اعتبار قفل شده ای پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["BrokerId"] = brokerId,
                    ["BrokerCreditId"] = brokerCreditId,
                }
            );

        public static Error InvalidStatusTransitionError(long brokerCreditId , long brokerId) =>
            Error.Create(
                code : "BrokerCredit.InvalidStatusTransitionError", 
                message : "در حال حاضر در همین وضعیت است" , 
                new Dictionary<string, object>
                {
                    ["BrokerId"] = brokerId,
                    ["BrokerCreditId"] = brokerCreditId,
                }
            );
    }
}
