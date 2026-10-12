using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Category
{
    public class CategoryErrors
    {
        public static Error RequestNullError()
            => Error.Create(
                code : "Category.RequestNullError" ,
                message : "درخواست نا معتبر است",
                new Dictionary<string, object>
                {
                    ["Error"] = "Request null error"
                }
        );

        public static Error NameExistOnParentCategoryError()
            => Error.Create(
                code : "Category.NameExistOnParentCategoryError",
                message : "این نام در این دسته بندی وجود دارد",
                new Dictionary<string, object>
                {
                    ["Error"] = "Name Exist On Parent Category"
                }
        );
    }
}
