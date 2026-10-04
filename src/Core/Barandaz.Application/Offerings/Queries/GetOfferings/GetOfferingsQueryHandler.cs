using Barandaz.Application.Contract.Persistence;
using Barandaz.Application.Framework.Queries;
using Barandaz.Application.Offerings.Queries.Common;
using Barandaz.Domian.Framework;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.GetOfferings
{
    public sealed class GetOfferingsQueryHandler
     : IQueryHandler<GetOfferingsQuery, IReadOnlyList<Result<OfferingDto>>>
    {
        private readonly IApplicationDbContext _context;

        public GetOfferingsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Result<OfferingDto>>> Handle(GetOfferingsQuery request, CancellationToken cancellationToken)
        {
            var skip = (request.PageNumber - 1) * request.PageSize;

            var offerings = await _context.Set<Domian.Offering.Offering>() // namespace را اصلاح کن
                .AsNoTracking()
                 
    .Skip(skip)
    .Take(request.PageSize)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new OfferingDto
                {
                    Id = x.Id.Value,
                    SupplierId = x.SupplierId,
                    SupplierBrokerId = x.SupplierBrokerId,
                    ProductType = x.ProductType.Name,
                    QualityGrade = x.QualityGrade.GradeName,
                    PackagingTypeId = x.PackagingTypeId,
                    TotalWeight = x.TotalWeight.Value,
                    SoldWeight = x.SoldWeight.Value,
                    ReservedWeight = x.ReservedWeight.Value,
                    AvailableWeight = x.TotalWeight.Value - x.SoldWeight.Value - x.ReservedWeight.Value,
                    MinimumOrderWeight = x.MinimumOrderWeight.Value,
                    BasePrice = x.BasePrice.Amount,
                    WeightUnit = x.TotalWeight.Unit,
                    Currency = x.BasePrice.Currency,
                    CreatedAt = x.CreatedAt,
                    ExpiryDate = x.ExpiryDate,
                    DeliveryTimeInDays = x.DeliveryTimeInDays,
                    BrokerApprovedAt = x.BrokerApprovedAt,
                    Description = x.Description,
                    ImageUrl = x.ImageUrl,
                    SourceReferenceId = x.SourceReferenceId,
                    TransportType = x.TransportType,
                    Status = x.Status.ToString(),
                    IsDeleted = x.IsDeleted,
                    SupplyChannel = x.SupplyChannel.ToString()
                })
                .ToListAsync(cancellationToken);

            return (IReadOnlyList<Result<OfferingDto>>)offerings;
        }
    }
}
