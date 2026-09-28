using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Wallet
{
    public enum WalletTransactionType
    {
        Deposit = 1,       // واریز
        Withdraw = 2,      // برداشت
        Purchase = 3,      // خرید (برداشت برای معامله)
        Refund = 4,        // بازگشت
        PlatformFee = 5,   // کارمزد پلتفرم
        Settlement = 6     // تسویه
    }
}
