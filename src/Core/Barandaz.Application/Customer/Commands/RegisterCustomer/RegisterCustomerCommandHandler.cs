using Barandaz.Application.Contract;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.IRepositories;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.RegisterCustomer
{
    public class RegisterCustomerCommandHandler : IRequestHandler<RegisterCustomerCommand , Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICustomerRepository _customerRepository;
        private readonly IIdGenerator<long> _idGenerator;
        public RegisterCustomerCommandHandler(
              IUserRepository userRepository 
            , IUnitOfWork unitOfWork 
            , ICustomerRepository customerRepository
            , IIdGenerator<long> idGenerator
            )
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _customerRepository = customerRepository;
            _idGenerator = idGenerator;
        }
        async Task<Result> IRequestHandler<RegisterCustomerCommand, Result>.Handle(RegisterCustomerCommand request, CancellationToken ct)
        {
            if (request == null)
                return Result.Failure(CustomerErrors.RequestNullError());

            User? user = await _userRepository.GetByIdAsync(UserId.From(request.UserId));
            if (user is null)
                return Result.Failure(CustomerErrors.UserNotRegisteredError());

            Barandaz.Domian.Customer.Customer? customer = await _customerRepository.GetByUserIdAsync(UserId.From(request.UserId));
            if(customer is  not null) 
            {
                if (customer.Status == CustomerStatus.Approved)
                    return Result.Failure(CustomerErrors.CustomerAlreadyRegisteredError(customer.Id.Value));
                if (customer.Status == CustomerStatus.Inactive)
                    return Result.Failure(CustomerErrors.CustomerAccountIsInInactiveStatusError(customer.Id.Value));
                if(customer.Status == CustomerStatus.Pending)
                    return Result.Failure(CustomerErrors.CustomerIsInPendingStatusError(customer.Id.Value));
            }

            Result<Barandaz.Domian.Customer.Customer>  res= Barandaz.Domian.Customer.Customer.Register
                (
                    id: CustomerId.From(_idGenerator.GetId()),
                    userId: UserId.From(request.UserId),
                    name: request.Name,
                    lastName: request.LastName,
                    nationalCode: NationalCode.Create(request.NationalCode),
                    role: request.CustomerRole,
                    email: Email.Create(request.Email)
                );

            if (!res.IsSuccess)
                return Result.Failure(res.Error);
            customer = res.Value;
            user.SetUserRole(UserRole.Customer);
            await _customerRepository.AddAsync(customer , ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
