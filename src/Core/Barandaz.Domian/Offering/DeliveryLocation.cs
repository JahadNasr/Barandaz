using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{
    public  enum DeliveryLocation
    {
        ExWorks = 0,        // درب کارخانه/مزرعه (هزینه حمل با خریدار)
        FOB = 1,            // تحویل در مبدا بارگیری
        Delivered = 2       // تحویل در مقصد (هزینه حمل با فروشنده)
    }
}
