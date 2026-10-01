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
    public class RequestOtpCommandHandler : IRequestHandler<RequestOtpCommand, Result<Otp>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ISmsService _smsService;
        private readonly IUnitOfWork _unitOfWork;

        public RequestOtpCommandHandler(IUserRepository userRepository, ISmsService smsService, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _smsService = smsService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Otp>> Handle(RequestOtpCommand request, CancellationToken cancellationToken)
        {
            Result<Phone> phoneRes = Phone.Create(request.PhoneNumber);
            if (!phoneRes.IsSuccess)
                return Result.Failure<Otp>(phoneRes.Error);
            Otp otpCode = Otp.Generate();
            Result smsRes = await _smsService.SendOtpAsync(phoneRes.Value.Value, otpCode.Code);

            if (!smsRes.IsSuccess)
                return Result.Failure<Otp>(smsRes.Error);

            return Result<Otp>.Success(otpCode);
        }
    }
}
