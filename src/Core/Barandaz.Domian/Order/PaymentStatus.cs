using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Order
{
    public enum PaymentStatus
    {
        Pending = 0,             // در انتظار پرداخت/مسدودی
        PartiallyPaid = 1,       // پرداخت/مسدودی مرحله‌ای (جایگزین FirstPayed_Flag و ...)
        FullyPaid = 2,           // تسویه کامل
        Refunded = 3             // برگشت وجه
    }
}
