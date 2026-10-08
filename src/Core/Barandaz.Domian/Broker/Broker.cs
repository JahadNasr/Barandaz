
using Barandaz.Domian.Broker.Events;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Supply;
using Barandaz.Domian.User;
using Barandaz.Domian.Validity;
using Barandaz.Domian.Validity.Barandaz.Domian.Broker_Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Broker
{
    public class Broker  : AggregateRoot<BrokerId>
    {
        public long UserId { get; private set; }
        public string Name { get; private set; }
        public string LastName { get; private set; }
        public string FatherName { get; private set; }
        public NationalCode NationalCode { get; private set; }
        public string LandlinePhone { get; private set; } // تلفن ثابت
        public Address Address { get; private set; }
        public BrokerNatualStatus BrokerNatualStatus { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime BornDate { get; private set; }

        // navigation
        public User.User? User { get; set; }

        private Broker() { }

        private Broker
        (
            BrokerId id,
            long userId , 
            string name , 
            string lastName , 
            string fatherName , 
            NationalCode nationalCode , 
            Phone phoneNumber , 
            string landlinePhone , 
            Address address , 
            BrokerNatualStatus brokerNatualStatus,  
            DateTime bornDate
        )
        {
            Id = id;
            UserId = userId;
            Name = name;
            LastName = lastName;
            FatherName = fatherName;
            NationalCode = nationalCode;
            LandlinePhone = landlinePhone;
            Address = address;
            BrokerNatualStatus = brokerNatualStatus;
            BornDate = bornDate;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Broker> Register
        (
            BrokerId id,
            long userId,
            string name,
            string lastName,
            string fatherName,
            NationalCode nationalCode,
            Phone phoneNumber,
            string landlinePhone,
            Address address,
            BrokerNatualStatus brokerNatualStatus,
            DateTime bornDate
        )
        {
            if (id is null)
                return Result.Failure<Broker>(BrokerErrors.BrokerIdNullError());

            if (userId <= 0)
                return Result.Failure<Broker>(BrokerErrors.BrokerUserIdNullError());

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(fatherName))
                return Result.Failure<Broker>(BrokerErrors.BrokerNameNullError());

            if(nationalCode is null)
                return Result.Failure<Broker>(BrokerErrors.BrokerNationalCodeNullError());

            if(phoneNumber is null || string.IsNullOrWhiteSpace(landlinePhone))
                return Result.Failure<Broker>(BrokerErrors.BrokerPhoneNumberNullError());

            if(address is null)
                return Result.Failure<Broker>(BrokerErrors.BrokerAddressNullError());

            if(bornDate > DateTime.UtcNow)
                return Result.Failure<Broker>(BrokerErrors.BrokerBorndateInvalidError());


            Broker broker = new Broker(id, userId, name, lastName , fatherName ,
                nationalCode, phoneNumber , landlinePhone , address , brokerNatualStatus , bornDate);
            broker.AddDomainEvent(new BrokerCreatedEvnt(id.Value , userId));
            return Result<Broker>.Success(broker);
        }

        //public Result SignContract()
        //{
        //    if (SignStatus is not SignStatus.PendingToSign)
        //        return Result.Failure(BrokerErrors.NotInPendingToSignStatusError(Id.Value, UserId));
        //    SignStatus = SignStatus.Signed;
        //    AddDomainEvent(new ContractSignedEvent(Id.Value , UserId , ContractFileUrl));
        //    return Result.Success();
        //}
        
        //public Result ApproveContract()
        //{
        //    if (SignStatus is not SignStatus.Signed)
        //        return Result.Failure(BrokerErrors.NotInSignedStatusError(Id.Value, UserId));
        //    SignStatus = SignStatus.ApproveSign;
        //    AddDomainEvent(new ContractApprovedEvent(Id.Value , UserId , ContractFileUrl));
        //    return Result.Success();
        //}
        
        //public Result RejectContract()
        //{
        //    if (SignStatus is not SignStatus.Signed)
        //        return Result.Failure(BrokerErrors.NotInSignedStatusError(Id.Value, UserId));
        //    SignStatus = SignStatus.RejectSign;
        //    AddDomainEvent(new ContractSignedEvent(Id.Value , UserId , ContractFileUrl));
        //    return Result.Success();
        //}
    }
}
