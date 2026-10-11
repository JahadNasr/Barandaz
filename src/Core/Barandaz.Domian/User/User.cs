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
        public Phone PhoneNumber { get; private set; }
        public UserRole Role { get; private set; }
        public Otp? OtpCode { get; private set; } // کد تایید ارسال شده برای ورود
        public RefreshToken? RefreshToken { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // navigation
        public Customer.Customer? Customer { get; set; }
        public Broker.Broker? Broker { get; set; }

        private User() { } // برای EF Core

        private User(UserId id , Phone phone)
        {
            Id = id;
            PhoneNumber = phone;
            CreatedAt = DateTime.UtcNow;
            Role = UserRole.NotSet;
        }

        public static Result<User> Create(UserId id , Phone phoneNumber)
        {
            var user = new User(id , phoneNumber);
            user.AddDomainEvent(new UserCreatedEvent(id.Value , phoneNumber.Value));
            return Result<User>.Success(user);
        }


        public void SetUserRole(UserRole role) => Role = role;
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

