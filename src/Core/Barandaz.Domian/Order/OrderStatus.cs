using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Order
{
    public enum OrderStatus
    {
        Draft = 0,               // پیش‌نویس
    PendingFundsLock = 1,    // در انتظار مسدودی وجه (حساب وکالتی)
    BrokerConfirmed = 2,     // تایید توسط کارگزار خریدار
    Confirmed = 3,           // قطعی شده (آماده ارسال/تسویه)
    Completed = 4,           // پایان موفقیت‌آمیز چرخه سفارش
    Canceled = 5,            // لغو شده
    Disputed = 6             // دارای شکایت/اختلاف (جایگزین SueByBuyer_Flag در دیتابیس قدیم)
    }
}
