 using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Order;
using Barandaz.Domian.User.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.User
{
    public class User : AggregateRoot<UserId>
    {
        public UserId Id { get; private set; }
        public Phone PhoneNumber { get; private set; }
        public UserRole Role { get; private set; }
        public Otp? OtpCode { get; private set; } // کد تایید ارسال شده برای ورود
        public RefreshToken RefreshToken { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private User() { } // برای EF Core

        private User(UserId id , Phone phone , UserRole role)
        {
            Id = id;
            PhoneNumber = phone;
            Role = role;
            CreatedAt = DateTime.UtcNow;
        }

        public static User Create(UserId id , Phone phoneNumber, UserRole role)
        {
            var user = new User(id , phoneNumber, role);
            user.AddDomainEvent(new UserCreatedEvent(id.Value , phoneNumber.Value));
            return user;
        }

        public Result SetOtp(Otp otp)
        {
            OtpCode = Otp.Generate();
            AddDomainEvent(new OtpSetupedEvent(Id.Value, OtpCode.Code));
            return Result.Success();
        }

        public Result VerifyOtp(string code)
        {
            if (OtpCode == null)
                return Result.Failure(UserErrors.NullOtpError(Id.Value));

            if (!OtpCode.IsValid(code))
                return Result.Failure(UserErrors.InvalidOtpError(Id.Value));

            AddDomainEvent(new OtpVeifiedEvent(Id.Value));
            OtpCode = null; 
            return Result.Success();
        }

        public void SetRefreshToken(RefreshToken token) => RefreshToken = token;
        public void ClearRefreshToken() => RefreshToken = null;
    }

}

