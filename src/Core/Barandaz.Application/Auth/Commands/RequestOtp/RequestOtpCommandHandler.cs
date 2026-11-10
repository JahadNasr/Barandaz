using Barandaz.Application.Contract;
using Barandaz.Application.SmsService;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.IRepositories;
using Barandaz.Domian.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Auth.Commands.RequestOtp
{
    public class RequestOtpCommandHandler : IRequestHandler<RequestOtpCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IParsGreenSmsService _smsService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;

        public RequestOtpCommandHandler(
            IUserRepository userRepository, IParsGreenSmsService smsService,
            IUnitOfWork unitOfWork , IIdGenerator<long> idGenerator)
        {
            _userRepository = userRepository;
            _smsService = smsService;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;
        }

        public async Task<Result> Handle(RequestOtpCommand request, CancellationToken cancellationToken)
        {
            Result<Phone> phoneRes = Phone.Create(request.PhoneNumber);
            if (!phoneRes.IsSuccess)
                return Result.Failure(phoneRes.Error);

            User? user = await _userRepository.GetByPhoneNumberAsync(phoneRes.Value);
            if(user is null)
            {
                Result<User> createUser = User.Create(UserId.From(_idGenerator.GetId()), phoneRes.Value);
                if(!createUser.IsSuccess)
                    return Result.Failure(createUser.Error);

                user = createUser.Value;
                await _userRepository.AddAsync(user);
            }

            Otp otpCode = Otp.Generate();
            user.SetOtp(otpCode);
            Result smsRes = await _smsService.SendOtpAsync(phoneRes.Value.Value, otpCode.Code);

            if (!smsRes.IsSuccess)
                return Result.Failure(smsRes.Error);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
