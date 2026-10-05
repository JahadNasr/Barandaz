using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands
{
    public static class CustomerErrors
    {
        public static Error RegisterRequestNullError() =>
            Error.Create(
                code : "RegisterCustomer.RegisterRequestNullError" , 
                message : "در خواست نا معتبر" , 
                new Dictionary<string, object>
                {
                    ["Erroe"] = "Request null"
                }
            );

        public static Error UserNotRegisteredError() =>
            Error.Create(
                code : "RegisterCustomer.UserNotRegisteredError", 
                message : "کاربر هنوز شماره موبایل خود را ثبت نکرده است" , 
                new Dictionary<string, object>
                {
                    ["Erroe"] = "Request null"
                }
            );

        public static Error CustomerAlreadyRegisteredError(long customerId) =>
            Error.Create(
                code : "RegisterCustomer.CustomerAlreadyRegisteredError", 
                message : "این کاربر قبلا ثبت نام کرده است." , 
                new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                }
            );

        public static Error CustomerIsInPendingStatusError(long customerId) =>
            Error.Create(
                code : "RegisterCustomer.CustomerIsInPendingStatusError", 
                message : "اطلاعات کاربر قبلا ثبت شده و در انتظار تایید مدیر میباشد" , 
                new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                }
            );

        public static Error CustomerAccountIsInInactiveStatusError(long customerId) =>
            Error.Create(
                code : "RegisterCustomer.CustomerAccountIsInInactiveStatusError", 
                message : "حساب کاربر غیر فعال می باشد" , 
                new Dictionary<string, object>
                {
                    ["CustomerId"] = customerId
                }
            );
    }
}
