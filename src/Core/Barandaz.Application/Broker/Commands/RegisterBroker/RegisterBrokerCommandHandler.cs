using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Broker;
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

namespace Barandaz.Application.Broker.Commands.RegisterBroker
{
    public class RegisterBrokerCommandHandler : IRequestHandler<RegisterBrokerCommand, Result<long>>
    {
        private readonly IBrokerRepository _brokerRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;

        public RegisterBrokerCommandHandler(
            IBrokerRepository brokerRepository , 
            IUnitOfWork unitOfWork , 
            IIdGenerator<long> idGenerator , 
            IUserRepository userRepository
        )
        {
            _brokerRepository = brokerRepository;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
            _userRepository = userRepository;
        }

        public async Task<Result<long>> Handle(RegisterBrokerCommand request, CancellationToken cancellationToken)
        {
            if (!long.TryParse(request.UserId, out var userId))
                return Result.Failure<long>(BrokerErrors.UserNotFoundError());
            Domian.Broker.Broker? broker = await _brokerRepository.GetByUserIdAsync(UserId.From(userId) , cancellationToken);
            if (broker is not null)
                return Result.Failure<long>(BrokerErrors.BrokerIsAlreadyExistError());

            Domian.User.User? user = await _userRepository.GetByIdAsync(UserId.From(userId) , cancellationToken);
            if (user is null)
                return Result.Failure<long>(BrokerErrors.UserNotFoundError());
            if (user.Role is not UserRole.NotSet)
                return Result.Failure<long>(BrokerErrors.UserRoleAlreadySetedError());

            Result<Phone> phoneRes = Phone.Create(request.PhoneNumber);
            if (!phoneRes.IsSuccess)
                return Result.Failure<long>(phoneRes.Error);

            Result<Domian.Broker.Broker> res = Domian.Broker.Broker.Register(
                BrokerId.From(_idGenerator.GetId()),
                UserId.From(userId) , 
                request.Name , 
                request.LastName , 
                request.FatherName , 
                NationalCode.Create(request.NationalCode) , 
                phoneRes.Value , 
                string.IsNullOrWhiteSpace(request.LandlinePhone) ? null : request.LandlinePhone , 
                Address.Create(request.BrokerProvince , request.BrokerCity , request.BrokerAddress)  ,
                request.status ,
                request.BornDate ,
                request.CompanyName ,
                request.CompanyRegisterNumber ,
                request.CompanyNationalId
            );

            if (!res.IsSuccess)
                return Result.Failure<long>(res.Error);
            broker = res.Value;
            user.SetUserRole(UserRole.Broker);

            await _brokerRepository.AddAsync(broker , cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(broker.Id.Value);
        }
    }
}
