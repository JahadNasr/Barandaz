using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{
    public enum SettlementType
    {
        Cash = 0,       // نقدی (پرداخت کامل در زمان کوتاه)
        Forward = 1,    // سلف (پرداخت الان، تحویل در آینده)
        Credit = 2      // اعتباری (تحویل الان، پرداخت در آینده با تضمین بانکی)
    }
}
