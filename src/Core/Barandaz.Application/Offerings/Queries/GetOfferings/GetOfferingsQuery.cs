using Barandaz.Application.Extensions.Behaviors.QueryCahing;
using Barandaz.Application.Framework.Queries;
using Barandaz.Application.Offerings.Queries.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.GetOfferings;

public sealed record GetOfferingsQuery(int PageNumber = 1,
    int PageSize = 20) : ICachedQuery<IReadOnlyList<Result<OfferingDto>>>

{
    public string CacheKey => $"GET_Offering_QUERY_{PageNumber}";

    public TimeSpan? Expiration => TimeSpan.FromMinutes(10);
}
