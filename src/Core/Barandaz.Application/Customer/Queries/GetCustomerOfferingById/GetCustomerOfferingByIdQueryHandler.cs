using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Customer.Queries.GetCustomerModificationRequirementOfferings;
using Barandaz.Application.DTO.Customer;
using Barandaz.Application.DTO.Offering;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Queries.GetCustomerOfferingById
{
    public class GetCustomerOfferingByIdQueryHandler : IRequestHandler<GetCustomerOfferingByIdQuery, Result<OfferingDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOfferingRepository _offeringRepository;
        public GetCustomerOfferingByIdQueryHandler(ICustomerRepository customerRepository, IOfferingRepository offeringRepository)
        {
            _customerRepository = customerRepository;
            _offeringRepository = offeringRepository;
        }
        public async Task<Result<OfferingDto>> Handle(GetCustomerOfferingByIdQuery request, CancellationToken cancellationToken)
        {
            if (
                !long.TryParse(request.UserId, out var userId) 
                || !long.TryParse(request.OfferingId , out long offeringId)
                )
                return Result.Failure<OfferingDto>(CustomerErrors.InvlaidUserIdError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId), cancellationToken);
            if(customer is null)
                return Result.Failure<OfferingDto>(CustomerErrors.CustomerNotFoundError());

            Domian.Offering.Offering? offering = await _offeringRepository.GetByIdAsync(OfferingId.From(offeringId), cancellationToken);
            if(offering is null)
                return Result.Failure<OfferingDto>(CustomerErrors.OfferingNotFoundError());
               
            if(offering.SupplierId != customer.Id)
                return Result.Failure<OfferingDto>(CustomerErrors.OfferingNotFoundError());

            var res = new OfferingDto
            {
                ProductTypeName = offering.ProductType.Name,
                ProductId = offering.ProductId.ToString(),
                BasePrice = offering.BasePrice.Amount,
                Channel = offering.SupplyChannel,
                DeliveryAddress = offering.DeliveryLocation.HomeAddress,
                DeliveryCity = offering.DeliveryLocation.City,
                DeliveryProvince = offering.DeliveryLocation.Province,
                deliveryTimeInDays = offering.DeliveryTimeInDays,
                MinOrderQuantity = offering.MinimumOrderWeight.Value,
                PackageTypeId = offering.PackagingTypeId,
                QualityGradeName = offering.QualityGrade.GradeName,
                QualityStandardId = offering.QualityGrade.StandardId,
                totalWeight = offering.TotalWeight.Value,

            };
            return Result.Success(res);
                
        }
    }
}