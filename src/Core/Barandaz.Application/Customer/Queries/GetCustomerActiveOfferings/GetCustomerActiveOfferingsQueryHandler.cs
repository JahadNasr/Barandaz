using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.DTO.Customer;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Framework;
using Barandaz.Domian.IRepositories;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Queries.GetCustomerActiveOfferings
{
    public class GetCustomerActiveOfferingsQueryHandler : IRequestHandler<GetCustomerActiveOfferingsQuery, Result<List<CustomerOfferingDto>>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOfferingRepository _offeringRepository;
        public GetCustomerActiveOfferingsQueryHandler(ICustomerRepository customerRepository, IOfferingRepository offeringRepository)
        {
            _customerRepository = customerRepository;
            _offeringRepository = offeringRepository;
        }
        public async Task<Result<List<CustomerOfferingDto>>> Handle(GetCustomerActiveOfferingsQuery request, CancellationToken cancellationToken)
        {
            if(!long.TryParse(request.UserId, out var userId))
                return Result.Failure<List<CustomerOfferingDto>>(CustomerErrors.InvlaidUserIdError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId));
            if (customer is null)
                return Result.Failure<List<CustomerOfferingDto>>(CustomerErrors.CustomerNotFoundError());
            return Result.Success((await _offeringRepository.GetActiveOfferingsByIdAsync(customer.Id, cancellationToken))
            );
        }
    }
}
