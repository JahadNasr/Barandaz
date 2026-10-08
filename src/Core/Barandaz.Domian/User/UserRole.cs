using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.User
{
    public enum UserRole
    {
        Customer = 1 , 
        Broker = 2 , 
        Admin = 3 ,
        NotSet = 4 // برای زمانی که کاربر هنوز ثبت نام نهایی را انجام نداده و نقض ان هنوز مشخص نیست
    }
}
