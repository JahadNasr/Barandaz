using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer.Events
{
    public enum CustomerRole
    {
        Buyer = 1,  //  فقط خریدار
        Seller = 2 , //  فقط فروشنده
        Buyer_Seller = 1 //  هم خریدار و هم فروشنده
    }
}
