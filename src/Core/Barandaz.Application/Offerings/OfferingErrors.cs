using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings
{
    public static class OfferingErrors
    {
        public static Error BrokerNotFoundError()
            => Error.Create(
                code : "Offering.BrokerNotFoundError" ,
                message : "کارگزار پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "broker not found"
                }
            );

        public static Error InvalidIdError()
            => Error.Create(
                code : "Offering.InvalidIdError",
                message : "شناسه نامعتبر" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid id"
                }
            );
        public static Error InvalidUseIdError()
            => Error.Create(
                code : "Offering.InvalidUseIdError",
                message : "شناسه کاربری نامعتبر" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid userid"
                }
            );

        public static Error CustomerIsNotSellerError()
            => Error.Create(
                code : "Offering.CustomerIsNotSellerError",
                message : "این کاربر فقط میتواند به عنوان خریدار فعالیت کند" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Invalid role"
                }
            );
        public static Error CustomerNotFoundError()
            => Error.Create(
                code : "Offering.CustomerNotFoundError",
                message : "فروشنده ای با این شناسه پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Supplier not found"
                }
            );

        public static Error OfferingNotFoundError()
            => Error.Create(
                code : "Offering.OfferingNotFoundError",
                message : "عرضه پیدا نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Offering not found"
                }
            );

        public static Error OfferingAlreadyHasBrokerError()
            => Error.Create(
                code : "Offering.OfferingAlreadyHasBrokerError",
                message : "عرضه در حال حاضر یم کارگزار دارد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Offering already has broker"
                }
            );
    }
}
