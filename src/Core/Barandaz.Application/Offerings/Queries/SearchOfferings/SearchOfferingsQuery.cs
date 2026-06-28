using Barandaz.Application.Framework.Queries;
using Barandaz.Application.Offerings.Queries.Common;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.SearchOfferings
{
    public sealed record SearchOfferingsQuery(
     string? SearchTerm,
     string? ProductType,
     string? QualityGrade,
     string? Status,
     string? SupplyChannel,
     long? SupplierId,       
     long? BrokerId,         
     decimal? MinBasePrice,
     decimal? MaxBasePrice,
     decimal? MinAvailableWeight,
     decimal? MaxAvailableWeight,
     DateTime? CreatedFrom,
     DateTime? CreatedTo,
     int PageNumber = 1,
     int PageSize = 20
 ) : IQuery<Result<PagedResult<OfferingListItemDto>>>;
}
