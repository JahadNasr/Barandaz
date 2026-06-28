using Barandaz.Domian.Common;
using Barandaz.Domian.CreditLine.Events;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.CreditLine
{
    public sealed class CreditLine : AggregateRoot<CreditLineId>
    {
        public long BuyerId         { get; private set; }
        public Money CreditLimit { get; private set; } = default!;
        public Money ReservedCredit { get; private set; } = default!;
        public Money UsedCredit { get; private set; } = default!;
        public CreditLineStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // محاسباتی — ذخیره نمی‌شه
        public Money AvailableCredit =>
            Money.Create(CreditLimit.Amount - ReservedCredit.Amount - UsedCredit.Amount, CreditLimit.Currency);

        private CreditLine() : base(CreditLineId.Empty) { }

        private CreditLine(long buyerId, Money creditLimit) : base(CreditLineId.Empty)
        {
            BuyerId = buyerId;
            CreditLimit = creditLimit;
            ReservedCredit = Money.Create(0, creditLimit.Currency);
            UsedCredit = Money.Create(0, creditLimit.Currency);
            Status = CreditLineStatus.Active;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        // ─── Factory ────────────────────────────────────────────────────────────

        public static CreditLine Create(long buyerId, Money creditLimit)
        {
            if (buyerId <= 0)
                throw new DomainValidationException(
                    ErrorCodes.InvalidBuyer, "BuyerId is invalid.");

            if (creditLimit.Amount <= 0)
                throw new DomainValidationException(
                   ErrorCodes.InvalidLimit, "Credit limit must be greater than zero.");

            var creditLine = new CreditLine(buyerId, creditLimit);

            creditLine.AddDomainEvent(new CreditLineCreatedEvent(
                creditLine.Id, buyerId, creditLimit, creditLine.CreatedAt));

            return creditLine;
        }

        // ─── Domain Methods ──────────────────────────────────────────────────────

        /// <summary>
        /// قبل از ثبت خرید — بررسی و رزرو اعتبار
        /// </summary>
        public void Reserve(Money amount)
        {
            EnsureActive();

            if (amount.Amount <= 0)
                throw new DomainValidationException(
                 ErrorCodes.InvalidAmount, "Reserve amount must be greater than zero.");

            if (amount.Amount > AvailableCredit.Amount)
                throw new DomainValidationException(
                    ErrorCodes.InsufficientCredit,
                        $"Insufficient credit. Available: {AvailableCredit.Amount}, Requested: {amount.Amount}");

            ReservedCredit = Money.Create(ReservedCredit.Amount + amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditReservedEvent(Id, amount, AvailableCredit));
        }

        /// <summary>
        /// بعد از تسویه — مصرف اعتبار رزروشده (رزرو → مصرف)
        /// </summary>
        public void Consume(Money amount)
        {
            EnsureActive();

            if (amount.Amount > ReservedCredit.Amount)
                throw new DomainValidationException(
                    ErrorCodes.InvalidConsume,
                        "Cannot consume more than reserved credit.");

            ReservedCredit = Money.Create(ReservedCredit.Amount - amount.Amount, CreditLimit.Currency);
            UsedCredit = Money.Create(UsedCredit.Amount + amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditConsumedEvent(Id, amount, AvailableCredit));
        }

        /// <summary>
        /// بعد از تسویه نهایی — آزادسازی اعتبار مصرف‌شده برای معامله بعدی
        /// </summary>
        public void Release(Money amount)
        {
            if (amount.Amount > UsedCredit.Amount)
                throw new DomainValidationException(
                   ErrorCodes.InvalidRelease,
                        "Cannot release more than used credit.");

            UsedCredit = Money.Create(UsedCredit.Amount - amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditReleasedEvent(Id, amount, AvailableCredit));
        }

        /// <summary>
        /// لغو رزرو — مثلاً وقتی Transaction کنسل می‌شه
        /// </summary>
        public void CancelReservation(Money amount)
        {
            if (amount.Amount > ReservedCredit.Amount)
                throw new DomainValidationException(
                   ErrorCodes.InvalidRelease,
                        "Cannot cancel more than reserved credit.");

            ReservedCredit = Money.Create(ReservedCredit.Amount - amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditReleasedEvent(Id, amount, AvailableCredit));
        }

        public void UpdateLimit(Money newLimit)
        {
            EnsureActive();

            if (newLimit.Amount <= 0)
                throw new DomainValidationException(
                    ErrorCodes.InvalidLimit, "New credit limit must be greater than zero.");

            var oldLimit = CreditLimit;
            CreditLimit = newLimit;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditLimitUpdatedEvent(Id, oldLimit, newLimit));
        }

        public void Suspend()
        {
            if (Status != CreditLineStatus.Active)
                throw new DomainValidationException(
                   ErrorCodes.InvalidStatusTransition,
                        "Only active credit lines can be suspended.");

            Status = CreditLineStatus.Suspended;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Reactivate()
        {
            if (Status != CreditLineStatus.Suspended)
                throw new DomainValidationException(
                   ErrorCodes.InvalidStatusTransition,
                        "Only suspended credit lines can be reactivated.");

            Status = CreditLineStatus.Active;
            UpdatedAt = DateTime.UtcNow;
        }

        // ─── Private Helpers ─────────────────────────────────────────────────────

        private void EnsureActive()
        {
            if (Status != CreditLineStatus.Active)
                throw new DomainValidationException(
                   ErrorCodes.NotActive,
                        $"CreditLine is not active. Current status: {Status}");
        }
    }
}
