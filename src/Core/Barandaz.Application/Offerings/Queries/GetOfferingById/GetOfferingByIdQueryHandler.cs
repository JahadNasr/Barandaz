using Barandaz.Application.Contract.Persistence;
using Barandaz.Application.Framework.Queries;
using Barandaz.Application.Offerings.Queries.Common;
using Barandaz.Domian.Framework;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.GetOfferingById
{
    public sealed class GetOfferingByIdQueryHandler
     : IQueryHandler<GetOfferingByIdQuery, Result<OfferingDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetOfferingByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<OfferingDto>> Handle(GetOfferingByIdQuery request, CancellationToken cancellationToken)
        {
            var offering = await _context.Set<Domian.Offering.Offering>()
           .AsNoTracking()
           .Where(x => x.Id == request.Id && !x.IsDeleted)
           .Select(x => new OfferingDto
           {
               Id = x.Id,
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
           .FirstOrDefaultAsync(cancellationToken);

            if (offering == null)
             return Result.Failure<OfferingDto>(Error.NotFound($"عرضه‌ای با شناسه {request.Id} یافت نشد.",request.Id));

            return Result.Success(offering);
        }

       
    }
}
