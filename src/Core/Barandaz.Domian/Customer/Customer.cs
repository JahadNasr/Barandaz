using Barandaz.Domian.Common;
using Barandaz.Domian.Customer.Events;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer
{
    public class Customer : AggregateRoot<CustomerId>
    {
        public CustomerId Id { get; private set; }
        public long UserId { get; private set; }
        public string Name { get; private set; }
        public string LastName { get; private set; }
        public NationalCode NationalCode { get; private set; }
        public Email? Email { get; private set; }
        public CustomerStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; } // زمان ثبت نام
        public DateTime ApprovedAt { get; private set; } // زمان تایید توسط ادمین

        private Customer() { }
        private Customer(CustomerId id ,
            long userId ,
            string name ,
            string lastName ,
            NationalCode nationalCode ,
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
            if (email is not null)
                Email = email;
        }

        public static Customer Register(
            CustomerId id,
            long userId,
            string name,
            string lastName,
            NationalCode nationalCode,
            Email email = null
            )
        {
            if (id is null)
                throw new NullReferenceException("شناسه مشتری نا معتبر ");
            if (userId <= 0)
                throw new InvalidOperationException("شناشه کاربری نمیتواند صفر یا منفی باشد ");
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(lastName))
                throw new NullReferenceException("نام و نام خانوادگی نمی توانند خالی باشند ");
            if (nationalCode is null)
                throw new NullReferenceException("کد ملی نا معتبر ");
            Customer customer =  new Customer(id, userId, name, lastName, nationalCode, email);
            customer.AddDomainEvent(new CustomerCreatedEvent(id.Value, userId));
            return customer;
        }

        public Result Approve()
        {
            if (Status is not CustomerStatus.Pending)
                return Result.Failure(CustomerErrors.NotInPendingStatusError(Id.Value, UserId));
            Status = CustomerStatus.Approved;
            AddDomainEvent(new CustomerApprovedEvent(Id.Value , UserId));
            return Result.Success();
        }

        public Result Reject()
        {
            if (Status is not CustomerStatus.Pending)
                return Result.Failure(CustomerErrors.NotInPendingStatusError(Id.Value, UserId));
            Status = CustomerStatus.Inactive;
            AddDomainEvent(new CustomerRejectedEvent(Id.Value, UserId));
            return Result.Success();
        }
    }
}
