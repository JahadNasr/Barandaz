using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Supply
{
    public static class SupplyErrors
    {
        public static Error SupplyIdInvalidError()
            => Error.Create(
                code: "Supply.SupplyIdInvalidError",
                message: "شناسه معتبر نیست ",
                details: new Dictionary<string, object>()
                );
        
        public static Error SupplyQuantityNegativeError()
            => Error.Create(
                code: "Supply.SupplyQuantityNegativeError",
                message: "مقدار باید بزرگتر از صفر باشد",
                details: new Dictionary<string, object>()
                );
        
        public static Error SupplyMoneyNullError()
            => Error.Create(
                code: "Supply.SupplyMoneyNullError",
                message: "قیمت واحد معتبر نیست",
                details: new Dictionary<string, object>()
                );
        
        public static Error SupplyAddressNullError()
            => Error.Create(
                code: "Supply.SupplAddressNullError",
                message: "ادرس معتبر نیست",
                details: new Dictionary<string, object>()
                );
        
        public static Error SupplyIsNotInDraftStatusError(long id , long customerId)
            => Error.Create(
                code: "Supply.SupplyIsNotInDraftStatusError",
                message: "برای ثبت کارگزار ، حذف یا اضافه کردن محصول جدید ، عرضه باید در وضعیت پیش نویس قرار داشته باشد",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                }
                );
        
        public static Error SupplyItemNullError(long id , long customerId)
            => Error.Create(
                code: "Supply.SupplyItemNullError",
                message: "ایتم نا معتببر است",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                }
                );
        
        public static Error SupplyItemNotFoundError(long id , long customerId)
            => Error.Create(
                code: "Supply.SupplyItemNotFoundError",
                message: "ایتم پیدا نشد",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                }
                );
        
        public static Error SupplyIsNotInPendingToBrokerApprovalStatusError(long id , long customerId)
            => Error.Create(
                code: "Supply.SupplyIsNotInPendingToBrokerApprovalStatusError",
                message: "عرضه در وضعیت در انتظار تایید کارگزار نمیباشد",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId
                }
                );
        
        public static Error SupplyIsNotInPendingToBankApprovalStatusError(long id , long customerId , long brokerId)
            => Error.Create(
                code: "Supply.SupplyIsNotInPendingToBankApprovalStatusError",
                message: "عرضه در وضعیت در انتظار تایید بانک نمیباشد",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId ,
                    ["BrokerId"] = brokerId
                }
                );
        
        public static Error SupplyIsNotInApprovedStatusError(long id , long customerId , long brokerId)
            => Error.Create(
                code: "Supply.SupplyIsNotInApprovedStatusError",
                message: "عرضه در وضعیت در انتظار تایید شده قرار ندارد",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId ,
                    ["BrokerId"] = brokerId
                }
                );
        
       public static Error SupplyRevisionIsNullOrEmptyError(long id , long customerId , long brokerId)
            => Error.Create(
                code: "Supply.SupplyRevisionIsNullOrEmptyError",
                message: "موارد نیاز به اصلاح ذکر نشده",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId ,
                    ["BrokerId"] = brokerId 
                }
                );
        
        public static Error SupplyCancelationReasonIsNullOrEmptyError(long id , long customerId , long brokerId)
            => Error.Create(
                code: "Supply.SupplyCancelationReasonIsNullOrEmptyError",
                message: "دلیل کنسلی عرضه نمیتواند خالی باشد",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId ,
                    ["BrokerId"] = brokerId 
                }
                );

        public static Error SupplyItemsNullError(long id , long customerId , long brokerId)
            => Error.Create(
                code: "Supply.SupplyItemsNullError",
                message: "هیچ محصولی برای عرضه انتخاب نشده است",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId ,
                    ["BrokerId"] = brokerId 
                }
                );
        public static Error SupplyDescriptionEmptyError(long id , long customerId)
            => Error.Create(
                code: "Supply.SupplyItemsNullError",
                message: "توضیخات مربوط به عرضه نمیتواند خالی باشد",
                details: new Dictionary<string, object>()
                {
                    ["Id"] = id ,
                    ["CustomerId"] = customerId 
                }
                );
    }
}
