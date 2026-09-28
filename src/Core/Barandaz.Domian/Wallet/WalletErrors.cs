using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Wallet
{
    public static class WalletErrors
    {
        public static Error CustomerIdInvalidError(long customerId)
            => Error.Create(
                code: "Wallet.CustomerIdInvalidError",
                message: "شناسه مشتری باید بزرگتر از صفر باشد",
                details: new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                });
        
        public static Error WalletIdNullError(long customerId)
            => Error.Create(
                code: "Wallet.WalletIdNullError",
                message: "شناسه مشتری باید بزرگتر از صفر باشد",
                details: new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                });
        
        public static Error NotAtInProgressStateError(long id ,long customerId)
            => Error.Create(
                code: "Wallet.NotAtInProgressStateError",
                message: "فقط کیف پول هایی که در وضعیت در حال پردازش هستند قابل فعال و غیر فعال شدن هستند .",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                });
        
        public static Error BankWalletIdNullError(long id ,long customerId)
            => Error.Create(
                code: "Wallet.BankWalletIdNullError",
                message: "شناشه نا معتبر است",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                }); 
        
        public static Error ErrorMessageNullError(long id ,long customerId)
            => Error.Create(
                code: "Wallet.ErrorMessageNullError",
                message: "شناشه نا معتبر است",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                });
        
        public static Error WalletIsInactiveError(long id ,long customerId)
            => Error.Create(
                code: "Wallet.WalletIsInactiveError",
                message: "کیف پول غیر فعال است",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                });
        
        public static Error AmountIsLessThanZero(long id ,long customerId)
            => Error.Create(
                code: "Wallet.AmountIsLessThanZero",
                message: "مبلغ باید بزرگتر از صفر باشد",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                });
        
        public static Error NegativeBalenceError(long id ,long customerId)
            => Error.Create(
                code: "Wallet.NegativeBalenceError",
                message: "خطای موجودی منفی",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                });
    }
}
