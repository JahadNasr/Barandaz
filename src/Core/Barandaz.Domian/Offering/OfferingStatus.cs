using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{
    public enum OfferingStatus
    {
        Draft = 0,              // پیش‌نویس (در حال ثبت توسط کارگزار/تامین‌کننده)
        PendingApproval = 1,    // در انتظار تایید ناظر بورس
        ReadyForBoard = 2,      // تایید شده و آماده رفتن روی تابلو (منتظر رسیدن زمان حراج)
        Available = 3,          // روی تابلو و در حال معامله (حراج باز است)
        PartiallyReserved = 4,  // بخشی از آن رزرو/خریداری شده
        FullyReserved = 5,      // کاملاً رزرو/خریداری شده (در انتظار تسویه)
        Sold = 6,               // قطعی فروخته شده و تسویه شده
        Aggregated = 7,         // تجمیع شده (این عرضه خرد شده و رفته زیرمجموعه یک عرضه بزرگتر)
        Expired = 8,            // زمان حراج تمام شده و فروش نرفته
        Canceled = 9   ,         // لغو شده (توسط ناظر یا کارگزار قبل از معامله)
        ModificationRquirement = 10   ,         // درخواست اصلاح توسط کارگزار
        ApprovedByBroker = 11,
        RejectedByBroker = 12 , 
        PendingToBrokerApproval = 13
    }
}
