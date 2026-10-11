using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Product
{
    public static class ProductErrors
    {
        public static Error CategoryNotFoundError()
            => Error.Create(
                code : "Product.CategoryNotFoundError" , 
                message : "دسته بندی محصول یافت نشد" , 
                new Dictionary<string, object>
                {
                    ["Error"] = "Category not found error"
                }
            );
    }
}
