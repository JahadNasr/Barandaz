using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.EscrowAccount.Events;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.EscrowAccount
{
    public sealed class EscrowAccount : AggregateRoot<EscrowAccountId>
    {
        public TransactionId TransactionId { get; private set; } = default!;
        public CustomerId BuyerId { get; private set; }
        public CustomerId SellerId { get; private set; }
        public long? ClearingHouseId { get; private set; }

        public Money LockedAmount { get; private set; } = default!;
        public EscrowStatus Status { get; private set; }

        public DateTime OpenedAt { get; private set; }
        public DateTime? LockedAt { get; private set; }
        public DateTime? SettledAt { get; private set; }
        public DateTime? ReleasedAt { get; private set; }

        // برای EF Core
        private EscrowAccount() : base(EscrowAccountId.Empty) { }

        private EscrowAccount(
            TransactionId transactionId,
            CustomerId buyerId,
            CustomerId sellerId,
            Money lockedAmount,
            long? clearingHouseId) : base(EscrowAccountId.Empty)
        {
            TransactionId = transactionId;
            BuyerId = buyerId;
            SellerId = sellerId;
            LockedAmount = lockedAmount;
            ClearingHouseId = clearingHouseId;
            Status = EscrowStatus.Opened;
            OpenedAt = DateTime.UtcNow;
        }

        // ─── Factory ────────────────────────────────────────────────────────────

        public static EscrowAccount Open(
            TransactionId transactionId,
            CustomerId buyerId,
            CustomerId sellerId,
            Money lockedAmount,
            long? clearingHouseId = null)
        {
            if (buyerId.Value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidBuyer, "BuyerId is invalid.");
           
            if (sellerId.Value <= 0)
               
            throw new DomainValidationException(ErrorCodes.InvalidSeller, "SellerId is invalid");

            if (buyerId.Value == sellerId.Value)
             
            throw new DomainValidationException(ErrorCodes.BuyerSellerSame, "Buyer and seller cannot be the same.");

            if (lockedAmount.Amount <= 0)
               
            throw new DomainValidationException(ErrorCodes.InvalidAmount, "Locked amount must be greater than zero.");

            var escrow = new EscrowAccount(transactionId, buyerId, sellerId, lockedAmount, clearingHouseId);

            escrow.AddDomainEvent(new EscrowAccountOpenedEvent(
                escrow.Id,
                transactionId,
                buyerId.Value,
                sellerId.Value,
                lockedAmount,
                escrow.OpenedAt));

            return escrow;
        }

        // ─── Domain Methods ──────────────────────────────────────────────────────

        public void Lock()
        {
            if (Status != EscrowStatus.Opened)
                throw new DomainValidationException(
                   ErrorCodes.InvalidStatusTransition,
                        $"Cannot lock escrow in '{Status}' status.");

         
            Status = EscrowStatus.Locked;
            LockedAt = DateTime.UtcNow;

            AddDomainEvent(new EscrowLockedEvent(Id, LockedAmount, LockedAt.Value));
        }

        public void Settle()
        {
            if (Status != EscrowStatus.Locked)
                throw new DomainValidationException(
                    ErrorCodes.InvalidStatusTransition,
                        $"Cannot settle escrow in '{Status}' status.");

            Status = EscrowStatus.Settled;
            SettledAt = DateTime.UtcNow;

            AddDomainEvent(new EscrowSettledEvent(Id, SellerId.Value, LockedAmount, SettledAt.Value));
        }

        public void Release()
        {
            if (Status != EscrowStatus.Locked)
                throw new DomainValidationException(
                 ErrorCodes.InvalidStatusTransition,
                        $"Cannot release escrow in '{Status}' status.");

            Status = EscrowStatus.Released;
            ReleasedAt = DateTime.UtcNow;

            AddDomainEvent(new EscrowReleasedEvent(Id, BuyerId.Value, LockedAmount, ReleasedAt.Value));
        }

        public void Cancel()
        {
            if (Status is EscrowStatus.Settled or EscrowStatus.Cancelled)
                throw new DomainValidationException(
                   ErrorCodes.InvalidStatusTransition,
                        $"Cannot cancel escrow in '{Status}' status.");

            // اگه قفل بود، پول آزاد می‌شه
            if (Status == EscrowStatus.Locked)
                ReleasedAt = DateTime.UtcNow;

            Status = EscrowStatus.Cancelled;
        }
    }
}
