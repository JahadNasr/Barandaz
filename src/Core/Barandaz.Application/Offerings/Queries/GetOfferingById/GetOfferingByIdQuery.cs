using Barandaz.Application.Extensions.Behaviors.QueryCahing;
using Barandaz.Application.Framework.Queries;
using Barandaz.Application.Offerings.Queries.Common;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.GetOfferingById;

    public sealed record GetOfferingByIdQuery(OfferingId Id) : ICachedQuery<Result<OfferingDto>> 
   
{
    public string CacheKey => $"GET_Offering_QUERY_BY_ID_{Id}";

    public TimeSpan? Expiration => TimeSpan.FromMinutes(10);
}


