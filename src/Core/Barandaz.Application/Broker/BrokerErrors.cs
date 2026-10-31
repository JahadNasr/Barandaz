using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker
{
    public static class BrokerErrors 
    {
        public static Error BrokerIsAlreadyExistError()
            => Error.Create(
                code : "Broker.BrokerISAlreadyExistError" , 
                message : "کارگزار با این شناسه کاربری وجود دارد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Broker alredy exist"
                }
            );

        public static Error EmptyMessageError()
            => Error.Create(
                code : "Broker.EmptyMessageError", 
                message : "پیام خالی میباشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Empty message"
                }
            );

        public static Error OfferingNotFoundError()
            => Error.Create(
                code : "Broker.OfferingNotFoundError", 
                message : "عرضه ای ب این شناسه یافت نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Offering not found"
                }
            );

        public static Error CreditNotFoundError()
            => Error.Create(
                code : "Broker.CreditNotFoundError", 
                message : "اعتبار کارگزار پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "credit not found"
                }
            );

        public static Error UserNotFoundError()
            => Error.Create(
                code : "Broker.ErrorInGetBrokers", 
                message : "خطا در دریافت لیست کارگزاران" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Error in get brokers"
                }
            );

        public static Error ErrorInGetBrokers()
            => Error.Create(
                code : "Broker.UserNotFoundError", 
                message : "کاربری با این شناسه یافت نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "User not found"
                }
            );

        public static Error UserRoleAlreadySetedError()
            => Error.Create(
                code : "Broker.UserRoleAlreadySetedError", 
                message : "نقش این کاربر قبلا انتخاب شده است" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "User Role Already Seted"
                }
            );
    }
}
