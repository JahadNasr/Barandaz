using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Wallet
{
    public enum WalletStatus
    {
        InProgress = 1 , // در انتظار تایید از طرف بانک
        Active = 2 , 
        Inactive = 3 , 
        Blocked = 4 // مسدود شده توسط سامانه
    }
}
