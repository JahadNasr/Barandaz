using Barandaz.Application.Contract;
using Barandaz.Application.Customer.Commands;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerErrors = Barandaz.Application.Customer.Commands.CustomerErrors;

namespace Barandaz.Application.Customer.Commands.ConfirmBankAccount
{
    public class ConfirmBankAccountCommandHandler : IRequestHandler<ConfirmBankAccountCommand, Result>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ConfirmBankAccountCommandHandler(ICustomerRepository customerRepository , IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(ConfirmBankAccountCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
                return Result.Failure(CustomerErrors.RequestNullError());

            if (request.CustomerId <= 0)
                return Result.Failure(CustomerErrors.InvalidIdError());

            Domian.Customer.Customer? customer = await _customerRepository.GetByIdAsync(CustomerId.From(request.CustomerId));
            if (customer is null)
                return Result.Failure(CustomerErrors.CustomerNotFoundError());

            Result res = customer.ConfirmBankAccount();
            if (!res.IsSuccess)
                return res;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
