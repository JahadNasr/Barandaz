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
        public long? BrokerId { get; private set; }
        public long? EscrowAccountId { get; private set; }
        public long? CreditLineId { get; private set; }

        // ─── جزئیات معامله ─────────────────────────────────────────────
        public decimal Quantity { get; private set; }
        public Money UnitPrice { get; private set; } = default!;
        public Money TotalAmount { get; private set; } = default!;

      
        // ─── وضعیت و روش تسویه ─────────────────────────────────────────
        public TransactionStatus Status { get; private set; }
        public SettlementMethod SettlementMethod { get; private set; }
        public int SettlementWindowDays { get; private set; }

        // ─── تاریخ‌ها ───────────────────────────────────────────────────
        public DateTime CreatedAt { get; private set; }
        public DateTime? LockedAt { get; private set; }
        public DateTime? ShippedAt { get; private set; }
        public DateTime? SettledAt { get; private set; }

        // ─── EF Core ────────────────────────────────────────────────────
        private Transaction() : base(TransactionId.Empty) { }

        // ─── Factory ────────────────────────────────────────────────────
        /// <summary>
        /// ثبت اولیه معامله — قبل از چک اعتبار
        /// </summary>
        public static Transaction Create(
            long offeringId,
            long buyerId,
            decimal quantity,
            Money unitPrice,
            SettlementMethod settlementMethod,
            int settlementWindowDays,
            long? brokerId = null)
        {
            if (offeringId <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "OfferingId نامعتبر است.");

            if (buyerId <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "BuyerId نامعتبر است.");

            if (quantity <= 0)
                throw new DomainValidationException(
                    ErrorCodes.InvalidQuantity, "مقدار معامله باید بزرگ‌تر از صفر باشد.");

            if (settlementWindowDays <= 0)
                throw new DomainValidationException(
                    ErrorCodes.InvalidSettlementWindow, "پنجره تسویه باید بزرگ‌تر از صفر باشد.");

            var totalAmount = Money.Create(unitPrice.Amount * quantity, unitPrice.Currency);

            var transaction = new Transaction(TransactionId.Empty)
            {
                OfferingId = offeringId,
                BuyerId = buyerId,
                BrokerId = brokerId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                TotalAmount = totalAmount,
                Status = TransactionStatus.PendingCreditCheck,
                SettlementMethod = settlementMethod,
                SettlementWindowDays = settlementWindowDays,
                CreatedAt = DateTime.UtcNow
            };

            transaction.AddDomainEvent(new TransactionCreatedEvent(
                TransactionId: 0, // بعد از ذخیره در دیتابیس مقدار واقعی دارد
                OfferingId: offeringId,
                BuyerId: buyerId,
                TotalAmount: totalAmount.Amount,
                CreatedAt: transaction.CreatedAt
            ));

            return transaction;
        }

        private Transaction(TransactionId id) : base(id) { }

        // ─── Domain Methods ─────────────────────────────────────────────

        /// <summary>
        /// قفل کردن معامله پس از تأیید اعتبار و باز کردن Escrow
        /// </summary>
        public void Lock(long escrowAccountId, long? creditLineId = null)
        {
            if (Status != TransactionStatus.PendingCreditCheck)
                throw new DomainValidationException(
                    ErrorCodes.InvalidTransactionStatus,
                    $"فقط معاملات در وضعیت PendingCreditCheck قابل قفل شدن هستند. وضعیت فعلی: {Status}");

            if (escrowAccountId <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "EscrowAccountId نامعتبر است.");

            EscrowAccountId = escrowAccountId;
            CreditLineId = creditLineId;
            Status = TransactionStatus.Locked;
            LockedAt = DateTime.UtcNow;

            AddDomainEvent(new TransactionLockedEvent(
                TransactionId: Id.Value,
                EscrowAccountId: escrowAccountId,
                LockedAmount: TotalAmount.Amount,
                LockedAt: LockedAt.Value
            ));
        }

        /// <summary>
        /// ثبت ارسال کالا
        /// </summary>
        public void MarkAsShipped()
        {
            if (Status != TransactionStatus.Locked)
                throw new DomainValidationException(
                    ErrorCodes.InvalidTransactionStatus,
                    $"فقط معاملات قفل‌شده قابل ارسال هستند. وضعیت فعلی: {Status}");

            Status = TransactionStatus.Shipped;
            ShippedAt = DateTime.UtcNow;

            AddDomainEvent(new TransactionShippedEvent(
                TransactionId: Id.Value,
                ShippedAt: ShippedAt.Value
            ));
        }

        /// <summary>
        /// تسویه نهایی معامله
        /// </summary>
        public void Settle()
        {
            if (Status != TransactionStatus.Shipped)
                throw new DomainValidationException(
                    ErrorCodes.InvalidTransactionStatus,
                    $"فقط معاملات ارسال‌شده قابل تسویه هستند. وضعیت فعلی: {Status}");

            Status = TransactionStatus.Settled;
            SettledAt = DateTime.UtcNow;

            AddDomainEvent(new TransactionSettledEvent(
                TransactionId: Id.Value,
                SettledAmount: TotalAmount.Amount,
                SettledAt: SettledAt.Value
            ));
        }

        /// <summary>
        /// آزادسازی اعتبار پس از تسویه
        /// </summary>
        public void Release()
        {
            if (Status != TransactionStatus.Settled)
                throw new DomainValidationException(
                    ErrorCodes.InvalidTransactionStatus,
                    $"فقط معاملات تسویه‌شده قابل آزادسازی هستند. وضعیت فعلی: {Status}");

            Status = TransactionStatus.Released;
        }

        /// <summary>
        /// لغو معامله — فقط قبل از قفل شدن امکان‌پذیر است
        /// </summary>
        public void Cancel()
        {
            if (Status is TransactionStatus.Settled or TransactionStatus.Released)
                throw new DomainValidationException(
                    ErrorCodes.InvalidTransactionStatus,
                    "معامله تسویه‌شده یا آزادشده قابل لغو نیست.");

            Status = TransactionStatus.Cancelled;
        }

        // ─── Helpers ────────────────────────────────────────────────────

        public bool IsSettlementWindowExpired()
            => LockedAt.HasValue &&
               DateTime.UtcNow > LockedAt.Value.AddDays(SettlementWindowDays);
    }
}
