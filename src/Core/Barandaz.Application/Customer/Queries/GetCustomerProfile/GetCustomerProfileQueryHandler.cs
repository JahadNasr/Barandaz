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

namespace Barandaz.Application.Customer.Queries.GetCustomerProfile
{
    public class GetCustomerProfileQueryHandler : IRequestHandler<GetCustomerProfileQuery, Result<CustomerProfileDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        public GetCustomerProfileQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public async Task<Result<CustomerProfileDto>> Handle(GetCustomerProfileQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<CustomerProfileDto>(CustomerErrors.InvlaidUserIdError());
            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId));
            if (customer is null)
                return Result.Failure<CustomerProfileDto>(CustomerErrors.CustomerNotFoundError());

            CustomerProfileDto profile = new CustomerProfileDto
            {
                Id = customer.Id.Value.ToString(),
                Name = customer.Name,
                LastName = customer.LastName,
                NationalCode = customer.NationalCode.Value,
                Email = customer.Email.Value,
                CustomerRole = customer.Role.ToString(),
                CustomerStatus = customer.Status.ToString(),
                CreatedAt = customer.CreatedAt.ToString()
            };
            return Result.Success<CustomerProfileDto>(profile);
        }
    }
}
