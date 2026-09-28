using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Broker
{
    public enum SignStatus
    {
        PendingToSign = 1 , 
        Signed = 2 , 
        ApproveSign = 3 , 
        RejectSign = 4
    }
}
