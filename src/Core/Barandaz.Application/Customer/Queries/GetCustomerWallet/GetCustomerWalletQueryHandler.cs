using Barandaz.Application.Customer.Queries.GetCustomerProfile;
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

namespace Barandaz.Application.Customer.Queries.GetCustomerWallet
{
    public class GetCustomerWalletQueryHandler : IRequestHandler<GetCustomerWalletQuery , Result<CustomerWalletDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IWalletRepository _walletRepository;
        public GetCustomerWalletQueryHandler(ICustomerRepository customerRepository , IWalletRepository walletRepository)
        {
            _customerRepository = customerRepository;
            _walletRepository = walletRepository;
        }
        public async Task<Result<CustomerWalletDto>> Handle(GetCustomerWalletQuery request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<CustomerWalletDto>(CustomerErrors.InvlaidUserIdError());
            Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(userId));
            if (customer is null)
                return Result.Failure<CustomerWalletDto>(CustomerErrors.CustomerNotFoundError());

            var wallet = await _walletRepository.GetByCustomerIdAsync(customer.Id, cancellationToken);
            if (wallet is null)
                return Result.Failure<CustomerWalletDto>(CustomerErrors.WalletNotFoundError());

            return Result.Success<CustomerWalletDto>(wallet);
        }
    }
}
