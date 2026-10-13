using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Broker.Queries.GetOfferingRequests
{
    public class GetOggeringRequestsQueryValidator : AbstractValidator<GetOfferingRequestsQuery>
    {
        public GetOggeringRequestsQueryValidator()
        {
            RuleFor(x => x.BrokerId)
                .GreaterThan(0).WithMessage("شناسه کارگزار نا معتبر");
        }
    }
}
