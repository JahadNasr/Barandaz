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

namespace Barandaz.Application.Offerings.Queries.SearchOfferings
{
    public sealed class SearchOfferingsQueryHandler
     : IQueryHandler<SearchOfferingsQuery, Result<PagedResult<OfferingListItemDto>>>
    {
        private readonly IApplicationDbContext _context;

        public SearchOfferingsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PagedResult<OfferingListItemDto>>> Handle(
            SearchOfferingsQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Set<Domian.Offering.Offering>() 
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.Trim();

                query = query.Where(x =>
                    (x.Description != null && x.Description.Contains(search)) ||
                    (x.SourceReferenceId != null && x.SourceReferenceId.Contains(search)) ||
                    (x.TransportType != null && x.TransportType.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(request.ProductType))
            {
                var productType = request.ProductType.Trim();
                query = query.Where(x => x.ProductType.Name.Contains(productType));
            }

            if (!string.IsNullOrWhiteSpace(request.QualityGrade))
            {
                var qualityGrade = request.QualityGrade.Trim();
                query = query.Where(x => x.QualityGrade.GradeName.Contains(qualityGrade));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                var status = request.Status.Trim();
                query = query.Where(x => x.Status.ToString() == status);
            }

            if (!string.IsNullOrWhiteSpace(request.SupplyChannel))
            {
                var supplyChannel = request.SupplyChannel.Trim();
                query = query.Where(x => x.SupplyChannel.ToString() == supplyChannel);
            }

            if (request.SupplierId.HasValue)
                query = query.Where(x => x.SupplierId.Value == request.SupplierId.Value);

            if (request.BrokerId.HasValue)
                query = query.Where(x => x.SupplierBrokerId.Value == request.BrokerId.Value);

            // فیلترهای عددی (قیمت و وزن)
            if (request.MinBasePrice.HasValue)
                query = query.Where(x => x.BasePrice.Amount >= request.MinBasePrice.Value);

            if (request.MaxBasePrice.HasValue)
                query = query.Where(x => x.BasePrice.Amount <= request.MaxBasePrice.Value);

            if (request.MinAvailableWeight.HasValue)
                query = query.Where(x => (x.TotalWeight.Value - x.SoldWeight.Value - x.ReservedWeight.Value) >= request.MinAvailableWeight.Value);

            if (request.MaxAvailableWeight.HasValue)
                query = query.Where(x => (x.TotalWeight.Value - x.SoldWeight.Value - x.ReservedWeight.Value) <= request.MaxAvailableWeight.Value);

            // فیلترهای زمانی
            if (request.CreatedFrom.HasValue)
                query = query.Where(x => x.CreatedAt >= request.CreatedFrom.Value);

            if (request.CreatedTo.HasValue)
                query = query.Where(x => x.CreatedAt <= request.CreatedTo.Value);

  var totalCount = await query.CountAsync(cancellationToken);

            var skip = (request.PageNumber - 1) * request.PageSize;
          
            var items = await query
        .OrderByDescending(x => x.CreatedAt)
        .Skip(skip)
        .Take(request.PageSize)
        .Select(x => new OfferingListItemDto
        {
            Id = x.Id.Value,
            SupplierId = x.SupplierId,
            SupplierBrokerId = x.SupplierBrokerId.Value,
            ProductType = x.ProductType.Name,
            QualityGrade = x.QualityGrade.GradeName,
            PackagingTypeId = x.PackagingTypeId,
            TotalWeight = x.TotalWeight.Value,
            AvailableWeight = x.TotalWeight.Value - x.SoldWeight.Value - x.ReservedWeight.Value,
            MinimumOrderWeight = x.MinimumOrderWeight.Value,
            BasePrice = x.BasePrice.Amount,
            WeightUnit = x.TotalWeight.Unit,
            Currency = x.BasePrice.Currency,
            DeliveryTimeInDays = x.DeliveryTimeInDays,
            CreatedAt = x.CreatedAt,
            ExpiryDate = x.ExpiryDate,
            Status = x.Status.ToString(),
            SupplyChannel = x.SupplyChannel.ToString(),
            ImageUrl = x.ImageUrl
        })
        .ToListAsync(cancellationToken);


            return Result.Success(new PagedResult<OfferingListItemDto>
            {
                Items = items,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount
            });
        }
    }
}
