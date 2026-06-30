using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Order
{
    public class Order : AggregateRoot<OrderId>
    {
        // === شناسه و روابط ===
        public string TrackingCode { get; private set; } // جایگزین Code
        public long OfferingId { get; private set; }     // جایگزین SupplyId
        public long BuyerId { get; private set; }
        public long? BuyerBrokerId { get; private set; }

        // === مقادیر و مالی (Snapshot) ===
        // در زمان ثبت سفارش، قیمت واحد از Offering خوانده شده و اینجا کپی می‌شود
        public Weight RequestedWeight { get; private set; }
        public Money UnitPrice { get; private set; }     // قیمت واحد در زمان ثبت سفارش
        public Money TotalPrice { get; private set; }    // RequestedWeight * UnitPrice
        public Money TaxAmount { get; private set; }     // مبلغ مالیات 

        // === وضعیت‌ها ===
        public OrderStatus Status { get; private set; }
        public PaymentStatus PaymentStatus { get; private set; }
        public DeliveryStatus DeliveryStatus { get; private set; }

        // === تاریخ‌ها (Audit Trails) ===
        public DateTime CreatedAt { get; private set; }            // SubmitDate
        public DateTime? BrokerConfirmedAt { get; private set; }   // BrokerConfirmDate
        public DateTime? FundsLockedAt { get; private set; }       // زمان مسدودی پول در Escrow
        public DateTime? CanceledAt { get; private set; }
        public DateTime? DisputedAt { get; private set; }          // جایگزین SueDate

        // === سایر موارد ===
        public string? Description { get; private set; }
        public string? CancellationReason { get; private set; }    // دلیل لغو
        public bool IsCanceledByBuyer { get; private set; }        // CanceledByBuyer_Flag

        protected Order() { }
        private Order(
             OrderId id,
             string trackingCode,
             long offeringId,
             long buyerId,
             Weight requestedWeight,
             Money unitPrice,
             Money totalPrice,
             Money taxAmount,
             long? buyerBrokerId)
        {
            Id = id; 
            TrackingCode = trackingCode;
            OfferingId = offeringId;
            BuyerId = buyerId;
            RequestedWeight = requestedWeight;
            UnitPrice = unitPrice;
            TotalPrice = totalPrice;
            TaxAmount = taxAmount;
            BuyerBrokerId = buyerBrokerId;

            Status = OrderStatus.PendingFundsLock;
            PaymentStatus = PaymentStatus.Pending;
            DeliveryStatus = DeliveryStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        // متد Factory برای ایجاد سفارش جدید
        public static Order Create(
            OrderId orderId,
        long offeringId,
        long buyerId,
        Weight requestedWeight,
        Money unitPrice, // مقدار Offering.BasePrice را به این پاس می‌دهید
        decimal taxPercentage,
        long? buyerBrokerId = null)
        {
            // استفاده مستقیم از متدهای کلاس Money شما
            var totalPriceBase = unitPrice.Multiply(requestedWeight.Value);
            var taxAmount = totalPriceBase.Multiply(taxPercentage / 100m);

            var order = new Order
            {
                Id = orderId,
                TrackingCode = GenerateTrackingCode(), 
                OfferingId = offeringId,
                BuyerId = buyerId,
                BuyerBrokerId = buyerBrokerId,
                RequestedWeight = requestedWeight,
                UnitPrice = unitPrice,
                TotalPrice = totalPriceBase,
                TaxAmount = taxAmount,
                Status = OrderStatus.PendingFundsLock, // در ابتدا منتظر مسدودی وجه در حساب وکالتی هستیم
                PaymentStatus = PaymentStatus.Pending,
                DeliveryStatus = DeliveryStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            return order;
        }


        public Result LockFunds()
        {
            if (Status != OrderStatus.PendingFundsLock)
            
            return Result.Failure(OrderErrors.NotPendingFundsLock(Status.ToString()));


            Status = BuyerBrokerId.HasValue ? OrderStatus.BrokerConfirmed : OrderStatus.Confirmed;
            PaymentStatus = PaymentStatus.PartiallyPaid; // پول مسدود شده ولی هنوز به فروشنده داده نشده
            FundsLockedAt = DateTime.UtcNow;
            return Result.Success(Id);
        }

        // ۳. تایید کارگزار خریدار (در صورت وجود)
        public Result ApproveByBuyerBroker()
        {
            if (Status != OrderStatus.BrokerConfirmed)
             return Result.Failure(OrderErrors.NotPendingBrokerApproval(Status.ToString()));

            Status = OrderStatus.Confirmed;
            BrokerConfirmedAt = DateTime.UtcNow;
            return Result.Success(Id);
        }

        // ۴. شروع فرآیند ارسال بار
        public Result StartDelivery()
        {
            if (Status != OrderStatus.Confirmed)
             return Result.Failure(OrderErrors.NotConfirmedForDelivery(Status.ToString()));


            DeliveryStatus = DeliveryStatus.InTransit;
            return Result.Success(Id);
        }

        // ۵. تایید دریافت بار توسط خریدار و تسویه نهایی
        public Result ConfirmDeliveryAndSettle()
        {
            if (DeliveryStatus != DeliveryStatus.InTransit)
            return Result.Failure(OrderErrors.NotInTransit(Status.ToString()));

            DeliveryStatus = DeliveryStatus.Delivered;
            PaymentStatus = PaymentStatus.FullyPaid; // پول از Escrow به حساب فروشنده رفت
            Status = OrderStatus.Completed;
            return Result.Success(Id);
        }

        // ۶. ثبت شکایت / مغایرت در بار
        public Result RaiseDispute(string reason)
        {
            if (Status == OrderStatus.Completed || Status == OrderStatus.Canceled)
             return Result.Failure(OrderErrors.CannotDispute(Status.ToString()));

            Status = OrderStatus.Disputed;
            Description = reason;
            DisputedAt = DateTime.UtcNow;
            return Result.Success(Id);
        }

        // ۷. لغو سفارش
        public Result Cancel(string reason, bool byBuyer)
        {
            if (Status == OrderStatus.Completed || DeliveryStatus == DeliveryStatus.Delivered)
                return Result.Failure(OrderErrors.CannotCancel(Status.ToString(), DeliveryStatus.ToString()));

            Status = OrderStatus.Canceled;
            PaymentStatus = PaymentStatus.Refunded; // پول از مسدودی خارج و به خریدار برمی‌گردد
            CancellationReason = reason;
            IsCanceledByBuyer = byBuyer;
            CanceledAt = DateTime.UtcNow;
            return Result.Success(Id);
        }

        private static string GenerateTrackingCode()
        {
           return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }
    }

}
