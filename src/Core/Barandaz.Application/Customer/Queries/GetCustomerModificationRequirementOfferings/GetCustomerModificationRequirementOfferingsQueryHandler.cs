using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Customer.Queries.GetCustomerActiveOfferings;
using Barandaz.Application.DTO.Customer;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Queries.GetCustomerModificationRequirementOfferings
{
    public class GetCustomerModificationRequirementOfferingsQueryHandler : IRequestHandler<GetCustomerModificationRequirementOfferingsQuery, Result<List<CustomerModificationRequirementOfferingsDto>>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOfferingRepository _offeringRepository;
        public GetCustomerModificationRequirementOfferingsQueryHandler(ICustomerRepository customerRepository, IOfferingRepository offeringRepository)
        {
            _customerRepository = customerRepository;
            _offeringRepository = offeringRepository;
        }
        public async Task<Result<List<CustomerModificationRequirementOfferingsDto>>> Handle(GetCustomerModificationRequirementOfferingsQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<List<CustomerModificationRequirementOfferingsDto>>(CustomerErrors.InvlaidUserIdError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId));
            if (customer is null)
                return Result.Failure<List<CustomerModificationRequirementOfferingsDto>>(CustomerErrors.CustomerNotFoundError());
            return Result.Success((await _offeringRepository.GetModificationRequirementOfferingsByIdAsync(customer.Id, cancellationToken))
            );
        }
    }
}

