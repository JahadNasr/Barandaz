using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Supply
{
    public enum SupplyStatus
    {
        Draft = 1,                    // پیش‌نویس
        PendingBrokerApproval = 2,    // منتظر تایید کارگزار
        NeedsRevision = 3,            // نیاز به اصلاح
        RejectedByBroker = 4,         // رد شده توسط کارگزار
        PendingBankApproval = 5,      // منتظر تایید بانک
        RejectedByBank = 6,           // رد شده توسط بانک
        Approved = 7,                 // تایید شده
        OnBoard = 8,                  // روی تابلو
        Cancelled = 9                 // لغو شده
    }
}
