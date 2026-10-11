using Barandaz.Application.Contract;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.SetBankAccount
{
    public class SetBankAccountCommandHandler : IRequestHandler<SetBankAccountCommand, Result>
    {

        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SetBankAccountCommandHandler(ICustomerRepository customerRepository , IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(SetBankAccountCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
                return Result.Failure(CustomerErrors.RequestNullError());

            if(request.CustomerId <= 0)
                return Result.Failure(CustomerErrors.InvalidIdError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByIdAsync(CustomerId.From(request.CustomerId));
            if (customer is null)
                return Result.Failure(CustomerErrors.CustomerNotFoundError());

            BankAccount account = BankAccount.Create(request.ShebaNumber, request.CardNumber, request.AccountHolderName);
            customer.SetBankAccount(account);

            await _unitOfWork.SaveChangesAsync();
            return Result.Success();
        }
    }
}
