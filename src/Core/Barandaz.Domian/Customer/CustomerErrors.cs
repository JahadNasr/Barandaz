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
        public static Error NullReferenceError()
            => Error.Create(
                code: "Customer.NullReferenceError",
                message: "null reference value",
                details: new Dictionary<string, object>
                {
                    ["error"] = "null value"
                });
        public static Error NotInPendingStatusError(long id ,long userId)
            => Error.Create(
                code: "Customer.NotInPendingStatus",
                message: "فقط کاربران در انتظار تایید قابل نایید یا رد هستند.",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });
        public static Error ContractAlreadyConfirmedError(long id ,long userId) // قرارداد قبلا تایید شده
            => Error.Create(
                code: "Customer.ContractAlreadyConfirmed",
                message: "قرارداد قبلا توسط کاربر تایید شده است",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });

        public static Error BankAccountNullError(long id, long userId)
            => Error.Create(
                code: "Customer.BankAccountNull",
                message: "اطلاعات حساب بانکی نا معتبر است",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });
        
        public static Error BankAccountNotSetedError(long id, long userId)
            => Error.Create(
                code: "Customer.BankAccountNotSetedError",
                message: "هنوز اطلاعات بانکی کاربر ثبت نشده است",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });
        
        public static Error BankAccountAlreadyConfirmedError(long id, long userId)
            => Error.Create(
                code: "Customer.BankAccountAlreadyConfirmedError",
                message: "اطلاعات بانکی قبلا تایید شده اند",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });

        public static Error SupplyAlreadyExistError(long id, long userId)
            => Error.Create(
                code: "Customer.SupplyAlreadyExistError",
                message: "این عرضه قبلا ثبت شده است",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });

        public static Error SupplyNullError(long id, long userId)
            => Error.Create(
                code: "Customer.SupplyNullError",
                message: "عرضه نا معتبر",
                details: new Dictionary<string, object>
                {
                    ["Id"] = id,
                    ["UserId"] = userId
                });
    }
}
