using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{
    public enum CommissionPayer
    {
        Seller = 0,         // فقط فروشنده
        Buyer = 1,          // فقط خریدار
        Shared = 2,         // مشترک (درصدی از هر دو طرف کسر می‌شود)
        Exempt = 3          // معاف از کارمزد (برای شرایط خاص حمایتی)
    }
}
