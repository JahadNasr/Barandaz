using Barandaz.Application.Contract.Persistence.IRepositories;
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

namespace Barandaz.Application.Customer.Queries.GetCustomerOfferings
{
    public class GetCustomerOfferingsQueryHandler : IRequestHandler<GetCustomerOfferingsQuery, Result<List<CustomerOfferingDto>>>
    {
        private readonly IOfferingRepository _offeringRepository;
        private readonly ICustomerRepository _customerRepository;
        public GetCustomerOfferingsQueryHandler(IOfferingRepository offeringRepository , ICustomerRepository customerRepository)
        {
            _offeringRepository = offeringRepository;
            _customerRepository= customerRepository;
        }
        public async Task<Result<List<CustomerOfferingDto>>> Handle(GetCustomerOfferingsQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<List<CustomerOfferingDto>>(CustomerErrors.InvlaidUserIdError());
            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId));
            if (customer is null)
                return Result.Failure<List<CustomerOfferingDto>>(CustomerErrors.CustomerNotFoundError());

            return Result.Success<List<CustomerOfferingDto>>(await _offeringRepository.GetOfferingsByIdAsync(customer.Id, cancellationToken));
            
        }
    }
}
