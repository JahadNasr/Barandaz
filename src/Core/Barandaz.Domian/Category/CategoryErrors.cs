using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Category
{
    public static class CategoryErrors
    {
        public static Error CategoryNameNullError()
            => Error.Create(
                code: "User.CategoryNameNullError",
                message: "نام دسته بندی نمیتواند خالی باشد",
                details: new Dictionary<string, object>
                {
                });
    }
}
