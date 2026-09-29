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
                message: "برای ثبت کارگزار یا اضافه کردن محصول جدید ، عرضه باید در وضعیت پیش نویس قرار داشته باشد",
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
    }
}
