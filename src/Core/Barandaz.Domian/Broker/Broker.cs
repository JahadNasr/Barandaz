
using Barandaz.Domian.Broker.Events;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;

namespace Barandaz.Domian.Broker
{
    public class Broker  : AggregateRoot<BrokerId>
    {
        public UserId UserId { get; private set; }
        public string Name { get; private set; }
        public string LastName { get; private set; }
        public string FatherName { get; private set; }
        public NationalCode NationalCode { get; private set; }
        public string? LandlinePhone { get; private set; } // تلفن ثابت — اختیاری

        // ─── فیلدهای شخص حقوقی (فقط وقتی BrokerNatualStatus == Legal) ───
        public string? CompanyName { get; private set; }          // نام شرکت
        public string? CompanyRegisterNumber { get; private set; } // شماره ثبت
        public string? CompanyNationalId { get; private set; }    // شناسه ملی
        public Address Address { get; private set; }
        public BrokerNatualStatus BrokerNatualStatus { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime BornDate { get; private set; }


        private Broker() { }

        private Broker
        (
            BrokerId id,
            UserId userId , 
            string name , 
            string lastName , 
            string fatherName , 
            NationalCode nationalCode , 
            Phone phoneNumber , 
            string landlinePhone , 
            Address address , 
            BrokerNatualStatus brokerNatualStatus,  
            DateTime bornDate,
            string? companyName = null,
            string? companyRegisterNumber = null,
            string? companyNationalId = null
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
            CompanyName = companyName;
            CompanyRegisterNumber = companyRegisterNumber;
            CompanyNationalId = companyNationalId;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<Broker> Register
        (
            BrokerId id,
            UserId userId,
            string name,
            string lastName,
            string fatherName,
            NationalCode nationalCode,
            Phone phoneNumber,
            string? landlinePhone,
            Address address,
            BrokerNatualStatus brokerNatualStatus,
            DateTime bornDate,
            string? companyName = null,
            string? companyRegisterNumber = null,
            string? companyNationalId = null
        )
        {
            if (id is null)
                return Result.Failure<Broker>(BrokerErrors.BrokerIdNullError());

            if (userId.Value <= 0)
                return Result.Failure<Broker>(BrokerErrors.BrokerUserIdNullError());

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(fatherName))
                return Result.Failure<Broker>(BrokerErrors.BrokerNameNullError());

            if(nationalCode is null)
                return Result.Failure<Broker>(BrokerErrors.BrokerNationalCodeNullError());

            if(phoneNumber is null)
                return Result.Failure<Broker>(BrokerErrors.BrokerPhoneNumberNullError());

            if(address is null)
                return Result.Failure<Broker>(BrokerErrors.BrokerAddressNullError());

            if(bornDate > DateTime.UtcNow)
                return Result.Failure<Broker>(BrokerErrors.BrokerBorndateInvalidError());


            Broker broker = new Broker(id, userId, name, lastName , fatherName ,
                nationalCode, phoneNumber , landlinePhone , address , brokerNatualStatus , bornDate,
                companyName, companyRegisterNumber, companyNationalId);

            // اگر شخص حقوقی است، اطلاعات شرکت الزامی است
            if (brokerNatualStatus == BrokerNatualStatus.Legal)
            {
                if (string.IsNullOrWhiteSpace(companyName) ||
                    string.IsNullOrWhiteSpace(companyRegisterNumber) ||
                    string.IsNullOrWhiteSpace(companyNationalId))
                {
                    return Result.Failure<Broker>(BrokerErrors.LegalBrokerInfoRequiredError());
                }
            }
            broker.AddDomainEvent(new BrokerCreatedEvnt(id.Value , userId.Value));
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
