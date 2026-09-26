using Barandaz.Domian.Common;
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
        public UserStatus Status { get; private set; } // وضعیت تایید کاربر
        public Otp? OtpCode { get; private set; } // کد تایید ارسال شده برای ورود
        public RefreshToken RefreshToken { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private User() { } // برای EF Core

        private User(UserId id , Phone phone , UserRole role)
        {
            Id = id;
            PhoneNumber = phone;
            Role = role;
            Status = UserStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<User> Create(UserId id , Phone phoneNumber, UserRole role)
        {
            var user = new User(id , phoneNumber, role);
            user.AddDomainEvent(new UserCreatedEvent(id , phoneNumber));
            return Result<User>.Success(user);
        }

        public Result SetOtp(Otp otp)
        {
            OtpCode = Otp.Generate();
            return Result.Success();
        }

        public Result VerifyOtp(string code)
        {
            if (OtpCode == null)
                return Result.Failure(UserErrors.NullOtpError(Id.Value));

            if (!OtpCode.IsValid(code))
                return Result.Failure(UserErrors.InvalidOtpError(Id.Value));

            OtpCode = null; 
            return Result.Success();
        }

        public Result Approve()
        {
            if (Status != UserStatus.Pending)
                return Result.Failure(UserErrors.NotInPendingStatusError(Id.Value));

            Status = UserStatus.Approved;
            AddDomainEvent(new UserApprovedEvent(Id , PhoneNumber));
            return Result.Success();
        }

        public Result Reject()
        {
            if (Status != UserStatus.Pending)
                return Result.Failure(UserErrors.NotInPendingStatusError(Id.Value));

            Status = UserStatus.Inactive;
            AddDomainEvent(new UserRejectedEvent(Id , PhoneNumber));
            return Result.Success();
        }

        public void SetRefreshToken(RefreshToken token) => RefreshToken = token;
        public void ClearRefreshToken() => RefreshToken = null;
    }

}
}
