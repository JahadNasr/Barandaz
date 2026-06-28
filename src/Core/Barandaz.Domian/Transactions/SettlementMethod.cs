using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Transactions
{
    public enum SettlementMethod
    {
        CreditLine = 1,   // از طریق خط اعتباری
        Escrow = 2,   // از طریق حساب امانی
        Direct = 3    // پرداخت مستقیم
    }
}
