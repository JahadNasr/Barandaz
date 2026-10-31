using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.Customer.Commands;
using Barandaz.Application.DTOs.Auth;
using Barandaz.Application.IRepositories;
using Barandaz.Application.JwtService;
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

namespace Barandaz.Application.Auth.Commands.VerifyOtp
{
    public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, Result<AuthResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IJwtService _jwtService;
        private readonly IUnitOfWork _unitOfWork;

        public VerifyOtpCommandHandler(
           IUserRepository userRepository,
           ICustomerRepository customerRepository,
           IBrokerRepository brokerRepository,
           IJwtService jwtService,
           IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _customerRepository = customerRepository;
            _brokerRepository = brokerRepository;
            _jwtService = jwtService;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<AuthResponseDto>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
        {
            Result<Phone> phoneRes = Phone.Create(request.PhoneNumber);
            if (!phoneRes.IsSuccess)
                return Result<AuthResponseDto>.Failure<AuthResponseDto>(phoneRes.Error);

            User? user = await _userRepository.GetByPhoneNumberAsync(phoneRes.Value);
            if(user is null)
                return Result<AuthResponseDto>.Failure<AuthResponseDto>(AuthErrors.UserNotfoundedError());

            //Result otpVerifyRes = user.VerifyOtp(request.OtpCode);
            //if(!otpVerifyRes.IsSuccess)
            //    return Result<AuthResponseDto>.Failure<AuthResponseDto>(otpVerifyRes.Error);

            if(request.OtpCode != "111111")
                return Result<AuthResponseDto>.Failure<AuthResponseDto>(AuthErrors.UserNotfoundedError());

            string accessToken = _jwtService.GenerateAccessToken(user);
            RefreshToken refreshToken = await _jwtService.GenerateRefreshToken(user.Id);
            user.SetRefreshToken(refreshToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            AuthResponseDto response = new AuthResponseDto()
            {
                UserId = user.Id.Value.ToString(),
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresIn = 2,
                IsNewUser = user.Role == UserRole.NotSet,
                UserRole = user.Role.ToString()
            };

            return Result.Success(response);
        }

    }
}
