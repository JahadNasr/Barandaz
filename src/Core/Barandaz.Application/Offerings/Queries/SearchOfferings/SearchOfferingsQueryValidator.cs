using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.SearchOfferings
{
    public sealed class SearchOfferingsQueryValidator : AbstractValidator<SearchOfferingsQuery>
    {
        public SearchOfferingsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0);

            RuleFor(x => x.PageSize)
                .GreaterThan(0)
                .LessThanOrEqualTo(100);

            RuleFor(x => x.MinBasePrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinBasePrice.HasValue);

            RuleFor(x => x.MaxBasePrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxBasePrice.HasValue);

            RuleFor(x => x.MinAvailableWeight)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinAvailableWeight.HasValue);

            RuleFor(x => x.MaxAvailableWeight)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxAvailableWeight.HasValue);

            RuleFor(x => x)
                .Must(x => !x.MinBasePrice.HasValue || !x.MaxBasePrice.HasValue || x.MinBasePrice <= x.MaxBasePrice)
                .WithMessage("حداقل قیمت پایه نمی‌تواند بزرگ‌تر از حداکثر قیمت پایه باشد.");

            RuleFor(x => x)
                .Must(x => !x.MinAvailableWeight.HasValue || !x.MaxAvailableWeight.HasValue || x.MinAvailableWeight <= x.MaxAvailableWeight)
                .WithMessage("حداقل وزن موجود نمی‌تواند بزرگ‌تر از حداکثر وزن موجود باشد.");

            RuleFor(x => x)
                .Must(x => !x.CreatedFrom.HasValue || !x.CreatedTo.HasValue || x.CreatedFrom <= x.CreatedTo)
                .WithMessage("بازه تاریخ ایجاد نامعتبر است.");
        }
    }
}
