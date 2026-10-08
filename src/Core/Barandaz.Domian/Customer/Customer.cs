using Barandaz.Domian.Common;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Supply;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer
{
    public class Customer : AggregateRoot<CustomerId>
    {
        public long UserId { get; private set; }
        public string Name { get; private set; }
        public string LastName { get; private set; }
        public NationalCode NationalCode { get; private set; } // گد ملی
        public BankAccount BankAccount { get; private set; } // اطلاعات حساب بانکی 
        public Email? Email { get; private set; }
        public bool ContractConfirmation { get; private set; } // تایید قرارداد و محدودیت های حقوقی، تجاری سیستم
        public bool BankAccountConfirmation { get; private set; } // تایید اطلاعات بانکی کاربر
        public CustomerRole Role { get; private set; } // تنظیم نقش مشتری به عنوان خیردار ، فروشنده و یا هر دو
        public CustomerStatus Status { get; private set; } // وضعیت تایید کاربر توسط ادمین
        public DateTime CreatedAt { get; private set; } // زمان ثبت نام
        public DateTime? ApprovedAt { get; private set; } // زمان تایید توسط ادمین
        public DateTime? RejectedAt { get; private set; } // زمان رد شدن توسط ادمین

        private Customer() { }
        private Customer(
            CustomerId id ,
            long userId ,
            string name ,
            string lastName ,
            NationalCode nationalCode ,
            CustomerRole role ,
            Email email = null
            ) 
        {
            Id = id;
            UserId = userId;
            Name = name;
            LastName = lastName;
            NationalCode = nationalCode;
            Status = CustomerStatus.Pending;
            CreatedAt = DateTime.UtcNow;
            Role = role;
            ContractConfirmation = false;
            BankAccountConfirmation = false;
            if (email is not null)
                Email = email;
        }

        public static Result<Customer> Register(
            CustomerId id,
            long userId,
            string name,
            string lastName,
            NationalCode nationalCode,
            CustomerRole role,
            Email email = null
            )
        {
            if (id is null)
                return Result.Failure<Customer>(CustomerErrors.NullReferenceError());
            if (userId <= 0)
                return Result.Failure<Customer>(CustomerErrors.NullReferenceError());
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(lastName))
                return Result.Failure<Customer>(CustomerErrors.NullReferenceError());
            if (nationalCode is null)
                return Result.Failure<Customer>(CustomerErrors.NullReferenceError());

            Customer customer =  new Customer(id, userId, name, lastName, nationalCode, role , email);
            customer.AddDomainEvent(new CustomerCreatedEvent(id.Value, userId));
            return Result<Customer>.Success(customer);
        }

        public Result SetBankAccount(BankAccount account) // ثبت اطلاعات بانکی کاربر
        {
            if (account is null)
                return Result.Failure(CustomerErrors.BankAccountNullError(Id.Value , UserId));
            BankAccount = account;
            BankAccountConfirmation = false;
            return Result.Success();
        }

        public Result ConfirmBankAccount() // تایید حساب بانکی کاربر
        {
            if (BankAccount is null)
                return Result.Failure(CustomerErrors.BankAccountNotSetedError(Id.Value , UserId));
            if (BankAccountConfirmation)
                return Result.Failure(CustomerErrors.BankAccountAlreadyConfirmedError(Id.Value , UserId));

            BankAccountConfirmation = true;
            AddDomainEvent(new CustomerBankAccountConfirmedEvent(Id.Value, UserId, BankAccount.ShebaNumber));
            return Result.Success();
        }

        public Result ConfirmContract()
        {
            if (ContractConfirmation)
                return Result.Failure(CustomerErrors.ContractAlreadyConfirmedError(Id.Value, UserId));
            AddDomainEvent(new CustomerContractConfirmedEvent(Id.Value, UserId));
            ContractConfirmation = true;
            return Result.Success();
        }

        public Result Approve()
        {
            if (Status is not CustomerStatus.Pending)
                return Result.Failure(CustomerErrors.NotInPendingStatusError(Id.Value, UserId));
            Status = CustomerStatus.Approved;
            ApprovedAt = DateTime.UtcNow;
            AddDomainEvent(new CustomerApprovedEvent(Id.Value , UserId));
            return Result.Success();
        }

        public Result Reject()
        {
            if (Status is not CustomerStatus.Pending)
                return Result.Failure(CustomerErrors.NotInPendingStatusError(Id.Value, UserId));
            Status = CustomerStatus.Inactive;
            RejectedAt = DateTime.UtcNow;
            AddDomainEvent(new CustomerRejectedEvent(Id.Value, UserId));
            return Result.Success();
        }

        public Result ChangeRole(CustomerRole role)
        {
            AddDomainEvent(new CustomerRoleChangedEvent(Id.Value, UserId, Role.ToString(), role.ToString()));
            Role = role;
            return Result.Success();
        }


    }
}
