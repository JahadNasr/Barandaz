using Barandaz.Domian.Broker.Events;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Broker
{
    public class Broker  : AggregateRoot<BrokerId>
    {
        public BrokerId Id { get; private set; }
        public long UserId { get; private set; }
        public string Name { get; private set; }
        public string LastName { get; private set; }
        public SignStatus SignStatus { get; private set; }
        public NationalCode NationalCode { get; private set; }
        public string ContractFileUrl { get; private set; }
        public DateTime? ContractSignedAt { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Broker(BrokerId id , long userId, string name, NationalCode nationalCode,
                   string contractFileUrl, string lastName)
        {
            Id = id;
            UserId = userId;
            Name = name;
            LastName = lastName;
            NationalCode = nationalCode;
            ContractFileUrl = contractFileUrl;
            CreatedAt = DateTime.UtcNow;
            SignStatus = SignStatus.PendingToSign;
        }

        public static Broker Register(BrokerId id, long userId, string name, NationalCode nationalCode,
                   string contractFileUrl, string lastName)
        {
            if (id is null)
                throw new NullReferenceException("شناسه کارگزار نا معتبر");
            if (userId <= 0)
                throw new InvalidOperationException("شناسه کاربری نا معتبر");
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(lastName))
                throw new NullReferenceException("نام و نام خانوادگی نمی توانند خالی باشند");
            if(nationalCode is null)
                throw new NullReferenceException("کد ملی نا معتبر");
            if (string.IsNullOrWhiteSpace(contractFileUrl))
                throw new NullReferenceException("ادرس فایل قراداد معتبر نمی باشد");

            Broker broker = new Broker(id, userId, name, nationalCode, contractFileUrl, lastName);
            broker.AddDomainEvent(new BrokerCreatedEvnt(id.Value , userId));
            return broker;
        }

        public Result SignContract()
        {
            if (SignStatus is not SignStatus.PendingToSign)
                return Result.Failure(BrokerErrors.NotInPendingToSignStatusError(Id.Value, UserId));
            SignStatus = SignStatus.Signed;
            AddDomainEvent(new ContractSignedEvent(Id.Value , UserId , ContractFileUrl));
            return Result.Success();
        }
        
        public Result ApproveContract()
        {
            if (SignStatus is not SignStatus.Signed)
                return Result.Failure(BrokerErrors.NotInSignedStatusError(Id.Value, UserId));
            SignStatus = SignStatus.ApproveSign;
            AddDomainEvent(new ContractApprovedEvent(Id.Value , UserId , ContractFileUrl));
            return Result.Success();
        }
        
        public Result RejectContract()
        {
            if (SignStatus is not SignStatus.Signed)
                return Result.Failure(BrokerErrors.NotInSignedStatusError(Id.Value, UserId));
            SignStatus = SignStatus.RejectSign;
            AddDomainEvent(new ContractSignedEvent(Id.Value , UserId , ContractFileUrl));
            return Result.Success();
        }

    }
}
