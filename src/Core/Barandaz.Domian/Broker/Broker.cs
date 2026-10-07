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
        public Phone PhoneNumber { get; private set; }
        public string LandlinePhone { get; private set; } // تلفن ثابت
        public Address Address { get; private set; }
        public BrokerNatualStatus BrokerNatualStatus { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime BornDate { get; private set; }

        // Supplies
        private readonly List<Supply.Supply> _supplies;
        public IReadOnlyCollection<Supply.Supply> Supplies => _supplies.AsReadOnly();

        // Credit
        public Broker_Credit BrokerCredit { get; private set; }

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
            PhoneNumber = phoneNumber;
            LandlinePhone = landlinePhone;
            Address = address;
            BrokerNatualStatus = brokerNatualStatus;
            BornDate = bornDate;
            CreatedAt = DateTime.UtcNow;

            _supplies = new List<Supply.Supply>();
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


        public Result AddSupply(Supply.Supply supply)
        {
            if (supply is null)
                return Result.Failure(BrokerErrors.SupplyNullError(Id.Value));

            if (supply.SupplyStatus is not SupplyStatus.Draft)
                return Result.Failure(SupplyErrors.SupplyIsNotInDraftStatusError(supply.Id.Value, supply.CustomerId));
            supply.SelectBroker(Id.Value);
            _supplies.Add(supply);

            AddDomainEvent(new SupplyAddedToBrokerListEvent(Id.Value, supply.Id.Value));
            return Result.Success();
        }

        public Result RejectSupply(long supplyId , string rejectReason)
        {
            if (supplyId <= 0)
                return Result.Failure(BrokerErrors.SupplyNullError(Id.Value));

            Supply.Supply? supply = _supplies.FirstOrDefault(x => x.Id.Value == supplyId);

            if(supply is null)
                return Result.Failure(BrokerErrors.SupplyNullError(Id.Value));

            if (supply.SupplyStatus is not SupplyStatus.PendingBrokerApproval)
                return Result.Failure(SupplyErrors.SupplyIsNotInPendingToBrokerApprovalStatusError(supply.Id.Value, supply.CustomerId));
            supply.RejectedByBroker(rejectReason);
            _supplies.Remove(supply);

            AddDomainEvent(new SupplyRejectedByBrokerEvent(Id.Value, supply.Id.Value));
            return Result.Success();
        }

        public Result SendSupplyToRevision(long supplyId , string revisionNeeds)
        {
            if (supplyId <= 0)
                return Result.Failure(BrokerErrors.SupplyNullError(Id.Value));

            Supply.Supply? supply = _supplies.FirstOrDefault(x => x.Id.Value == supplyId);

            if(supply is null)
                return Result.Failure(BrokerErrors.SupplyNullError(Id.Value));

            if (supply.SupplyStatus is not SupplyStatus.PendingBrokerApproval)
                return Result.Failure(SupplyErrors.SupplyIsNotInPendingToBrokerApprovalStatusError(supply.Id.Value, supply.CustomerId));
            supply.RequestRevision(revisionNeeds);

            AddDomainEvent(new SupplySendToRevisionByBrokerEvent(Id.Value, supply.Id.Value , revisionNeeds));
            return Result.Success();
        }

        public Result CreateCredit(BrokerCreditId creditId , Money credit)
        {
            if (BrokerCredit is not null)
                return Result.Failure(BrokerErrors.CreditAlreadyCreatedError(Id.Value, BrokerCredit.Id.Value));
            if (creditId is null)
                return Result.Failure(BrokerErrors.BrokerCreditIdNullError(Id.Value));
            if(credit is null)
                return Result.Failure(BrokerErrors.InvalidMoneyError(Id.Value));

            Result<Broker_Credit> result = Broker_Credit.Create(creditId, Id.Value, credit);
            if (!result.IsSuccess)
                return result;
            BrokerCredit = result.Value;
            AddDomainEvent(new BrokerCreditCreatedEvent(Id.Value, creditId.Value, credit.Amount));
            return Result.Success();
        }

        public Result IncreaseCredit(Money amount)
        {
            if (amount is null)
                return Result.Failure(BrokerErrors.InvalidMoneyError(Id.Value));
            if(BrokerCredit is null)
                return Result.Failure(BrokerErrors.BrokerCreditNotCreatedError(Id.Value));

            Result result = BrokerCredit.IncreaseTotalCredit(amount);
            return result;
        }

        public Result DecreaseCredit(Money amount)
        {
            if (amount is null)
                return Result.Failure(BrokerErrors.InvalidMoneyError(Id.Value));
            if(BrokerCredit is null)
                return Result.Failure(BrokerErrors.BrokerCreditNotCreatedError(Id.Value));

            Result result = BrokerCredit.DecreaseTotalCredit(amount);
            return result;
        }
    }
}
