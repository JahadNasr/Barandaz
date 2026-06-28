using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.EscrowAccount
{
    public enum EscrowStatus
    {
        Opened = 1,
        Locked = 2,
        Settled = 3,
        Released = 4,
        Cancelled = 5
    }
}
