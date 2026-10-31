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

namespace Barandaz.Application.Customer.Queries.GetCustomerBalenceQuery
{
    public class GetCustomerBalenceQueryHandler : IRequestHandler<GetCustomerBalenceQuery, Result<CustomerBalanceDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IWalletRepository _walletRepository;
        public GetCustomerBalenceQueryHandler(ICustomerRepository customerRepository , IWalletRepository walletRepository)
        {
            _customerRepository = customerRepository;
            _walletRepository = walletRepository;
        }
        public async Task<Result<CustomerBalanceDto>> Handle(GetCustomerBalenceQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<CustomerBalanceDto>(CustomerErrors.InvlaidUserIdError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId));
            if(customer is null)
                return Result.Failure<CustomerBalanceDto>(CustomerErrors.CustomerNotFoundError());

            var res = await _walletRepository.GetCustomerBalenceAsync(customer.Id);
            if(res is null)
                return Result.Failure<CustomerBalanceDto>(CustomerErrors.WalletNotFoundError());

            return Result.Success<CustomerBalanceDto>(res);

        }
    }
}
