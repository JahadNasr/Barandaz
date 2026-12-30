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

        public static Error BrokerIdNullError()
            => Error.Create(
                code: "Broker.BrokerIdNullError",
                message: "شناسه نامعتبر است",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "BrokerId null"
                });

        public static Error BrokerUserIdNullError()
            => Error.Create(
                code: "Broker.BrokerUserIdNullError",
                message: "شناسه کاربری نامعتبر است",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "UserId null"
                });

        public static Error BrokerNameNullError()
            => Error.Create(
                code: "Broker.BrokerNameNullError",
                message: "نام، نام خانوادگی ای نام پدر نا معتبر است",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Name null"
                });

        public static Error BrokerNationalCodeNullError()
            => Error.Create(
                code: "Broker.BrokerNationalCodeNullError",
                message: "کد ملی نا معتبر",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "National code null"
                });

        public static Error BrokerPhoneNumberNullError()
            => Error.Create(
                code: "Broker.BrokerPhoneNumberNullError",
                message: "تلفن نا معتبر",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Phone null"
                });

        public static Error BrokerAddressNullError()
            => Error.Create(
                code: "Broker.BrokerAddressNullError",
                message: "ادرس نا معتبر",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Address null"
                });

        public static Error BrokerBorndateInvalidError()
            => Error.Create(
                code: "Broker.BrokerBorndateInvalidError",
                message: "تاریخ تولد نا معتبر",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Invalid born date"
                });

        public static Error SupplyNullError(long brokerId)
            => Error.Create(
                code: "Broker.SupplyNullError",
                message: "عرضه نا معتبر است",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Supply null",
                    ["BrokerId"] =  brokerId
                });

        public static Error InvalidMoneyError(long brokerId)
            => Error.Create(
                code: "Broker.InvalidMoneyError",
                message: "مبلغ نا معتبر است",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Money null",
                    ["BrokerId"] =  brokerId
                });

        public static Error CreditAlreadyCreatedError(long brokerId , long creditId)
            => Error.Create(
                code: "Broker.CreditAlreadyCreatedError",
                message: "اعتبار کارگزار قبلا ساخته شده است",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Money null",
                    ["BrokerId"] =  brokerId,
                    ["CreditId"] =  creditId
                });

        public static Error BrokerCreditIdNullError(long brokerId)
            => Error.Create(
                code: "Broker.BrokerCreditIdNullError",
                message: "شناسه اعتبار نا معتبر",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Money null",
                    ["BrokerId"] =  brokerId
                });

        public static Error BrokerCreditNotCreatedError(long brokerId)
            => Error.Create(
                code: "Broker.BrokerCreditNullError",
                message: "اعتبار کارگزار هنوز ساخته نشده است",
                details: new Dictionary<string, object>
                {
                    ["Error"] = "Money null",
                    ["BrokerId"] =  brokerId
                });


        public static Error LegalBrokerInfoRequiredError()
            => Error.Create(
                code: "Broker.LegalInfoRequired",
                message: "برای کارگزار حقوقی، نام شرکت، شماره ثبت و شناسه ملی الزامی است.");
    }
}
