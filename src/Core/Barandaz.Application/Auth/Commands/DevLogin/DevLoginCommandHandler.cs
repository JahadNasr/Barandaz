using Barandaz.Application.Contract;
using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Application.IRepositories;
using Barandaz.Domian.IRepositories;
using Barandaz.Application.DTOs.Auth;
using Barandaz.Application.JwtService;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Barandaz.Application.Auth.Commands.DevLogin
{
    public class DevLoginCommandHandler : IRequestHandler<DevLoginCommand, Result<AuthResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdGenerator<long> _idGenerator;
        private readonly bool _enabled;
        private readonly string _password;

        public DevLoginCommandHandler(
            IUserRepository userRepository,
            IJwtService jwtService,
            IUnitOfWork unitOfWork,
            IIdGenerator<long> idGenerator,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _unitOfWork = unitOfWork;
            _idGenerator = idGenerator;

            // تنظیمات از appsettings → بخش DevLogin
            _enabled = configuration.GetValue<bool>("DevLogin:Enabled");
            _password = configuration["DevLogin:Password"] ?? string.Empty;
        }

        public async Task<Result<AuthResponseDto>> Handle(DevLoginCommand request, CancellationToken cancellationToken)
        {
            if (!_enabled)
                return Result<AuthResponseDto>.Failure<AuthResponseDto>(
                    Error.Create("DevLogin.Disabled", "ورود سریع غیرفعال است. از ورود با کد پیامکی استفاده کنید."));

            if (string.IsNullOrWhiteSpace(_password) || request.Password != _password)
                return Result<AuthResponseDto>.Failure<AuthResponseDto>(
                    Error.Create("DevLogin.WrongPassword", "رمز ورود سریع اشتباه است."));

            Result<Phone> phoneRes = Phone.Create(request.PhoneNumber);
            if (!phoneRes.IsSuccess)
                return Result<AuthResponseDto>.Failure<AuthResponseDto>(phoneRes.Error);

            // کاربر موجود یا ساخت کاربر جدید (مثل جریان درخواست کد)
            User? user = await _userRepository.GetByPhoneNumberAsync(phoneRes.Value);
            if (user is null)
            {
                Result<User> createUser = User.Create(UserId.From(_idGenerator.GetId()), phoneRes.Value);
                if (!createUser.IsSuccess)
                    return Result<AuthResponseDto>.Failure<AuthResponseDto>(createUser.Error);

                user = createUser.Value;
                await _userRepository.AddAsync(user);
            }

            string accessToken = _jwtService.GenerateAccessToken(user);
            RefreshToken refreshToken = await _jwtService.GenerateRefreshToken(user.Id);
            user.SetRefreshToken(refreshToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new AuthResponseDto
            {
                UserId = user.Id.Value.ToString(),
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresIn = 2,
                IsNewUser = user.Role == UserRole.NotSet,
                UserRole = user.Role.ToString()
            });
        }
    }
}
