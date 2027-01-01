using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Transactions.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Transactions
{

    public sealed class Transaction : AggregateRoot<TransactionId>
    {
        // ─── شناسه‌های مرتبط ───────────────────────────────────────────
        public long OfferingId { get; private set; }
        public long BuyerId { get; private set; }
        public long SellerId { get; private set; }
        public long? BrokerId { get; private set; }
        public long? CreditLineId { get; private set; }

        // ─── جزئیات معامله ─────────────────────────────────────────────
        public decimal Quantity { get; private set; }
        public Money UnitPrice { get; private set; } = default!;
        public Money TotalAmount { get; private set; } = default!;
        public Money PlatformFee { get; private set; } = default!;
        public Money NetToSeller { get; private set; } = default!;

        // ─── وضعیت و روش تسویه ─────────────────────────────────────────
        public TransactionStatus Status { get; private set; }
        public int SettlementWindowDays { get; private set; }
        public string? EscrowReference { get; private set; }

        // ─── تاریخ‌ها ───────────────────────────────────────────────────
        public DateTime CreatedAt { get; private set; }
        public DateTime? LockedAt { get; private set; }
        public DateTime? ShippedAt { get; private set; }
        public DateTime? SettledAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }



        private Transaction() { }

        private Transaction(
            TransactionId id,
            long offeringId,
            long buyerId,
            long sellerId,
            decimal quantity,
            Money unitPrice,
            Money platformFee,
            int settlementWindowDays,
            long? brokerId)
        {
            Id = id;
            OfferingId = offeringId;
            BuyerId = buyerId;
            SellerId = sellerId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            PlatformFee = platformFee;
            SettlementWindowDays = settlementWindowDays;
            BrokerId = brokerId;

            TotalAmount = Money.Create(unitPrice.Amount * quantity, unitPrice.Currency);
            NetToSeller = Money.Create(TotalAmount.Amount - platformFee.Amount, TotalAmount.Currency);

            Status = TransactionStatus.PendingCreditCheck; // وضعیت دقیق‌تر از کد شما
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        // ─── Factory ────────────────────────────────────────────────────────────

          public static Result<Transaction> Create(
        TransactionId id, // دریافت شناسه تولید شده (Snowflake) از بیرون
        long offeringId,
        long buyerId,
        long sellerId,
        decimal quantity,
        Money unitPrice,
        Money platformFee,
        int settlementWindowDays,
        long? brokerId = null)
        {
            if (offeringId <= 0) return Result.Failure<Transaction>(TransactionErrors.InvalidOfferingId);
            if (buyerId <= 0) return Result.Failure<Transaction>(TransactionErrors.InvalidBuyerId);
            if (sellerId <= 0) return Result.Failure<Transaction>(TransactionErrors.InvalidSellerId);

            if (quantity <= 0)
                return Result.Failure<Transaction>(TransactionErrors.InvalidQuantity);

            if (settlementWindowDays <= 0)
                return Result.Failure<Transaction>(TransactionErrors.InvalidSettlementWindow);

            var totalAmount = unitPrice.Amount * quantity;
            if (platformFee.Amount < 0 || platformFee.Amount >= totalAmount)
                return Result.Failure<Transaction>(TransactionErrors.InvalidFee);

            // استفاده از شناسه پاس داده شده
            var transaction = new Transaction(
                id,
                offeringId, buyerId, sellerId, quantity, unitPrice, platformFee, settlementWindowDays, brokerId);

            transaction.AddDomainEvent(new TransactionCreatedEvent(
                transaction.Id, buyerId, sellerId, transaction.TotalAmount));

            return transaction;
        }

        // ─── Domain Methods ──────────────────────────────────────────────────────

        public Result Lock(string escrowReference, long? creditLineId)
        {
            if (Status != TransactionStatus.PendingCreditCheck && Status != TransactionStatus.PendingBrokerApproval)
                return Result.Failure(TransactionErrors.InvalidStatusTransition);

            if (string.IsNullOrWhiteSpace(escrowReference))
                return Result.Failure(TransactionErrors.InvalidEscrowReference);

            Status = TransactionStatus.Locked;
            EscrowReference = escrowReference;
            CreditLineId = creditLineId; // ذخیره ارتباط با خط اعتباری
            LockedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;

            AddDomainEvent(new FundsLockedEvent(Id, EscrowReference));

            return Result.Success();
        }

        // ─── فرایند خرید دو مرحله‌ای (مصوب BPMN) ────────────────────────
        //
        // مرحله ۱: خریدار درخواست خرید را ثبت می‌کند (کارگزار خود را انتخاب کرده است)
        public static Result<Transaction> CreatePurchaseRequest(
            TransactionId id,
            long offeringId,
            long buyerId,
            long sellerId,
            decimal quantity,
            Money unitPrice,
            Money platformFee,
            int settlementWindowDays,
            long brokerId)
        {
            var created = Create(
                id, offeringId, buyerId, sellerId,
                quantity, unitPrice, platformFee,
                settlementWindowDays, brokerId);

            if (!created.IsSuccess)
                return created;

            created.Value.Status = TransactionStatus.PendingBrokerApproval;
            return created;
        }

        // مرحله ۲: رد درخواست توسط کارگزار
        public Result Reject()
        {
            if (Status != TransactionStatus.PendingBrokerApproval)
                return Result.Failure(TransactionErrors.InvalidStatusTransition);

            Status = TransactionStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
            return Result.Success();
        }

        // کد رهگیری معامله — TH-{عرضه}-TRK-{معامله}
        public string TrackingCode => $"TH-{OfferingId}-TRK-{Id.Value}";

        // ─── لغو معامله (رد درخواست خرید توسط کارگزار یا انصراف) ────────
        public Result Cancel()
        {
            if (Status == TransactionStatus.Settled || Status == TransactionStatus.Released)
                return Result.Failure(TransactionErrors.InvalidStatusTransition);

            Status = TransactionStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
            return Result.Success();
        }

        // ─── Helpers ────────────────────────────────────────────────────
        public bool IsSettlementWindowExpired() =>
            LockedAt.HasValue && DateTime.UtcNow > LockedAt.Value.AddDays(SettlementWindowDays);
    }


}
