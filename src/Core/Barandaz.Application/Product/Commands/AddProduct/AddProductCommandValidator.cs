using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Product.Commands.AddProduct
{
    public class AddProductCommandValidator : AbstractValidator<AddProductCommand>
    {
        public AddProductCommandValidator()
        {
            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("کد دسته بندی نا معتبر");

            RuleFor(x => x.FeePercentage)
                .GreaterThan(0).WithMessage("درصد کارمزد بندی نا معتبر");

            RuleFor(x => x.PenaltyPercentage)
                .GreaterThan(0).WithMessage("درصد جریمه بندی نا معتبر");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("نام محصول نمیتواند خالی باشد")
                .NotNull().WithMessage("نام محصول معتبر نمی باشد");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("توضیحات محصول نمیتواند خالی باشد")
                .NotNull().WithMessage("توضیحات محصول معتبر نمی باشد");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("بارگزاری عکس محصول اجباری می باشد")
                .NotNull().WithMessage("ادرس عکس محصول نا معتبر");
        }
    }
}
