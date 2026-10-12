using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Category.Commands.AddCategory
{
    public class AddCategoryCommandValidator : AbstractValidator<AddCategoryCommand>
    {
        public AddCategoryCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("نام دسته بندی نمیتواند خالی باشد")
                .NotNull().WithMessage("نام دسته بندی نا معتبر است");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("توضیحات دسته بندی نمیتواند خالی باشد")
                .NotNull().WithMessage("توضیحات دسته بندی نا معتبر است");
        }
    }
}
