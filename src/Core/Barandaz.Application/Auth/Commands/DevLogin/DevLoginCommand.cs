using Barandaz.Application.DTOs.Auth;
using Barandaz.Domian.Framework;
using MediatR;

namespace Barandaz.Application.Auth.Commands.DevLogin
{
    /// <summary>
    /// ورود سریع با شماره موبایل + رمز عبور (بدون کد پیامکی) —
    /// مخصوص توسعه و تست؛ با تنظیمات DevLogin در appsettings فعال/غیرفعال می‌شود.
    /// </summary>
    public class DevLoginCommand : IRequest<Result<AuthResponseDto>>
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
