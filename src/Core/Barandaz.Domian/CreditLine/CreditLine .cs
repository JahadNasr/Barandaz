using Barandaz.Domian.Common;
using Barandaz.Domian.CreditLine.Events;
using Barandaz.Domian.Customer;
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
        public CustomerId BuyerId { get; private set; }
        public Money CreditLimit { get; private set; } = default!;
        public Money ReservedCredit { get; private set; } = default!;
        public Money UsedCredit { get; private set; } = default!;
        public CreditLineStatus Status { get; private set; }

        // نگهداری رزروهای فعال برای جلوگیری از لغو اشتباه یا مصرف بیش از حد
        private readonly List<ActiveReservation> _activeReservations = new();
        public IReadOnlyCollection<ActiveReservation> ActiveReservations => _activeReservations.AsReadOnly();

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // محاسباتی — ذخیره نمی‌شه
        // Available = Limit - Reserved - Used
        public Money AvailableCredit =>
            Money.Create(CreditLimit.Amount - ReservedCredit.Amount - UsedCredit.Amount, CreditLimit.Currency);

        private CreditLine() { }

        private CreditLine(CreditLineId id, CustomerId buyerId, Money creditLimit)
        {
            Id = id;
            BuyerId = buyerId;
            CreditLimit = creditLimit;
            ReservedCredit = Money.Create(0, creditLimit.Currency);
            UsedCredit = Money.Create(0, creditLimit.Currency);
            Status = CreditLineStatus.Active;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        // ─── Factory ────────────────────────────────────────────────────────────

        public static Result<CreditLine> Create(CreditLineId id, CustomerId buyerId, Money creditLimit)
        {
            if (buyerId.Value <= 0)
                return Result.Failure<CreditLine>(CreditLineErrors.InvalidBuyer);

            if (creditLimit.Amount <= 0)
                return Result.Failure<CreditLine>(CreditLineErrors.InvalidLimit);

            var creditLine = new CreditLine(id, buyerId, creditLimit);

            creditLine.AddDomainEvent(new CreditLineCreatedEvent(
                creditLine.Id, buyerId.Value, creditLimit, creditLine.CreatedAt));

            return creditLine;
        }

        // ─── Domain Methods ──────────────────────────────────────────────────────

        public Result Reserve(long orderId, Money amount)
        {
            var activeCheck = EnsureActive();
            if (activeCheck.IsFailure)
                return activeCheck;

            if (amount.Amount <= 0)
                return Result.Failure(CreditLineErrors.InvalidAmount);

            if (_activeReservations.Any(r => r.OrderId == orderId))
                return Result.Failure(CreditLineErrors.DuplicateTransaction);

            if (amount.Amount > AvailableCredit.Amount)
                return Result.Failure(CreditLineErrors.InsufficientCredit);

            _activeReservations.Add(new ActiveReservation(orderId, amount));
            ReservedCredit = Money.Create(ReservedCredit.Amount + amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditReservedEvent(Id, amount, AvailableCredit));

            return Result.Success();
        }

        public Result Consume(long orderId)
        {
            var activeCheck = EnsureActive();
            if (activeCheck.IsFailure)
                return activeCheck;

            var reservation = _activeReservations.FirstOrDefault(r => r.OrderId == orderId);
            if (reservation is null)
                return Result.Failure(CreditLineErrors.ReservationNotFound);

            _activeReservations.Remove(reservation);

            ReservedCredit = Money.Create(ReservedCredit.Amount - reservation.Amount.Amount, CreditLimit.Currency);
            UsedCredit = Money.Create(UsedCredit.Amount + reservation.Amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditConsumedEvent(Id, reservation.Amount, AvailableCredit));

            return Result.Success();
        }

        public Result CancelReservation(long orderId)
        {
            var reservation = _activeReservations.FirstOrDefault(r => r.OrderId == orderId);
            if (reservation is null)
                return Result.Failure(CreditLineErrors.ReservationNotFound);

            _activeReservations.Remove(reservation);

            ReservedCredit = Money.Create(ReservedCredit.Amount - reservation.Amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditReservationCancelledEvent(Id, orderId, reservation.Amount, AvailableCredit));

            return Result.Success();
        }

        public Result Release(Money amount, string paymentReferenceId)
        {
            if (amount.Amount <= 0)
                return Result.Failure(CreditLineErrors.InvalidAmount);

            if (amount.Amount > UsedCredit.Amount)
                return Result.Failure(CreditLineErrors.InvalidRelease);

            UsedCredit = Money.Create(UsedCredit.Amount - amount.Amount, CreditLimit.Currency);
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditReleasedEvent(Id, paymentReferenceId, amount, AvailableCredit));

            return Result.Success();
        }

        public Result UpdateLimit(Money newLimit)
        {
            if (Status != CreditLineStatus.Active)
                return Result.Failure(CreditLineErrors.NotActive);

            if (newLimit.Amount <= 0)
                return Result.Failure(CreditLineErrors.InvalidLimit);

            var oldLimit = CreditLimit;
            CreditLimit = newLimit;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new CreditLimitUpdatedEvent(Id, oldLimit, newLimit));

            return Result.Success();
        }

        private Result EnsureActive()
        {
            if (Status != CreditLineStatus.Active)
                return Result.Failure(CreditLineErrors.NotActive);

            return Result.Success();
        }

        public Result Suspend()
        {
            if (Status != CreditLineStatus.Active)
                return Result.Failure(CreditLineErrors.InvalidStatusTransition);

            Status = CreditLineStatus.Suspended;
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }

        public Result Reactivate()
        {
            if (Status != CreditLineStatus.Suspended)
                return Result.Failure(CreditLineErrors.InvalidStatusTransition);

            Status = CreditLineStatus.Active;
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }
    }

    public class ActiveReservation
    {
        public long OrderId { get; private set; }
        public Money Amount { get; private set; }
        public DateTime ReservedAt { get; private set; }

        private ActiveReservation()
        {
            
        }

        public ActiveReservation(long orderId, Money amount)
        {
            OrderId = orderId;
            Amount = amount;
            ReservedAt = DateTime.UtcNow;
        }
    }


}
