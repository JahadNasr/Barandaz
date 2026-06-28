using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Order
{
    public enum DeliveryStatus
    {
        Pending = 0,             // در انتظار ارسال
        InTransit = 1,           // در حال حمل (جایگزین Transport_Flag)
        Delivered = 2,           // تحویل شده
        RejectedByBuyer = 3      // عدم تایید بار توسط خریدار
    }
}
