using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Transactions
{
    public enum TransactionStatus
    {
        PendingCreditCheck = 1,  // ثبت خرید، در انتظار تأیید اعتبار
        Locked = 2,        // اعتبار تأیید شد، مبلغ قفل شد
        Shipped = 3,        // کالا ارسال شد
        Settled = 4,        // تسویه نهایی انجام شد
        Released = 5,        // آزاد شده برای معامله بعدی
        Cancelled = 6,        // لغو شده
        PendingBrokerApproval = 7 // درخواست خرید ثبت شده، در انتظار تأیید کارگزار خریدار
    }
}
