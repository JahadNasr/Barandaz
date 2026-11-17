using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer
{
    public static class CustomerErrors
    {
        public static Error InvlaidUserIdError ()=>
            Error.Create(
                code : "Customer.InvlaidUserIdError" , 
                message : "شناسه کاربری نا معتبر" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Error in saving file"
                }
            );
        public static Error FileStorageError ()=>
            Error.Create(
                code : "Customer.FileStorageError", 
                message : "مشکلی در ذخیره فایل رخ داد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid userId"
                }
            );

        public static Error OfferingNotFoundError ()=>
            Error.Create(
                code : "Customer.OfferingNotFoundError", 
                message : "عرضه پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Offering not found"
                }
            );

        public static Error CustomerNotFoundError ()=>
            Error.Create(
                code : "Customer.CustomerNotFoundError", 
                message : "مشتری با این شناسه کاربری پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Customer not found "
                }
            );

        public static Error WalletNotFoundError ()=>
            Error.Create(
                code : "Customer.WalletNotFoundError", 
                message : "کیف پول مشتری پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Wallet not found "
                }
            );

        public static Error RequestNullError() =>
            Error.Create(
                code: "RegisterCustomer.RequestNullError",
                message: "در خواست نا معتبر",
                new Dictionary<string, object>
                {
                    ["Erroe"] = "Request null"
                }
            );

        public static Error UserNotRegisteredError() =>
            Error.Create(
                code: "RegisterCustomer.UserNotRegisteredError",
                message: "کاربر هنوز شماره موبایل خود را ثبت نکرده است",
                new Dictionary<string, object>
                {
                    ["Erroe"] = "Request null"
                }
            );

        public static Error CustomerAlreadyRegisteredError(long customerId) =>
            Error.Create(
                code: "RegisterCustomer.CustomerAlreadyRegisteredError",
                message: "این کاربر قبلا ثبت نام کرده است.",
                new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                }
            );

        public static Error CustomerIsInPendingStatusError(long customerId) =>
            Error.Create(
                code: "RegisterCustomer.CustomerIsInPendingStatusError",
                message: "اطلاعات کاربر قبلا ثبت شده و در انتظار تایید مدیر میباشد",
                new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                }
            );

        public static Error CustomerAccountIsInInactiveStatusError(long customerId) =>
            Error.Create(
                code: "RegisterCustomer.CustomerAccountIsInInactiveStatusError",
                message: "حساب کاربر غیر فعال می باشد",
                new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                }
            );

        public static Error InvalidIdError() =>
            Error.Create(
                code: "RegisterCustomer.InvalidIdError",
                message: "شناسه نا معتبر",
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid id"
                }
            );

        public static Error InvalidMinOrderError() =>
            Error.Create(
                code: "RegisterCustomer.InvalidMinOrderError",
                message: "حداقل سفارش باید بیش از صفر باشد",
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid min order"
                }
            );

        public static Error InvalidExpireDateError() =>
            Error.Create(
                code: "RegisterCustomer.InvalidExpireDateError",
                message: "تاریخ انقضای نا معتبر",
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid expiration date"
                }
            );

        public static Error InvalidDeliveryDateError() =>
            Error.Create(
                code: "RegisterCustomer.InvalidDeliveryDateError",
                message: "تاریخ تحویل نا معتبر",
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid delivery date"
                }
            );

        public static Error CustomerNotApprovedError(long customerId) =>
            Error.Create(
                code: "RegisterCustomer.CustomerNotApprovedError",
                message: "مشتری هنوز توسط مدیر تایید نشده است",
                new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                }
        );

        public static Error SupplyAlreadyExistError(long supplyId) =>
            Error.Create(
                code: "RegisterCustomer.SupplyAlreadyExistError",
                message: "چنین عرضه ای قبلا ثبت شده است",
                new Dictionary<string, object>
                {
                    ["SupplyId"] = supplyId
                }
        );
    }
}
