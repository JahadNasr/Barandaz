using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering.Events;

namespace Barandaz.Domian.Offering
{
    public sealed class Offering : AggregateRoot<long>
    {
        public string? TradingSymbol { get; private set; }
        // اطلاعات اصلی
        public long SupplierId { get; private set; }
        /// <summary>
       
      
        public long? ParentOfferingId { get; private set; } // برای عرضه‌های خرد که تجمیع شده‌اند
        public bool IsAggregated => ParentOfferingId.HasValue;
        public SettlementType Settlement { get; private set; }
        public CommissionPayer CommissionPayer { get; private set; }
        public string DeliveryLocation { get; private set; }
        public DateTimeOffset? AuctionStartTime { get; private set; } // زمان شروع معامله روی تابلو
        public DateTimeOffset? AuctionEndTime { get; private set; }   // زمان پایان معامله
        /// </summary>
        public long? SupplierBrokerId { get; private set; }
        public long ProductId { get; private set; }
        public QualityGrade QualityGrade { get; private set; }
        public int PackagingTypeId { get; private set; }

        // وزن و قیمت
        public Weight TotalWeight { get; private set; }
        public Weight SoldWeight { get; private set; }
        public Weight ReservedWeight { get; private set; }
        public Weight AvailableWeight => TotalWeight.Subtract(SoldWeight).Subtract(ReservedWeight);
        public Weight MinimumOrderWeight { get; private set; }
        public Money BasePrice { get; private set; } // قیمت پایه به ازای هر کیلوگرم

        // زمان‌بندی
        public DateTime CreatedAt { get; private set; }
        public DateTime? ExpiryDate { get; private set; }
        public int DeliveryTimeInDays { get; private set; }
        public DateTime? BrokerApprovedAt { get; private set; }

        // اطلاعات تکمیلی
        public string? Description { get; private set; }
        public string? InternalNotes { get; private set; }
        public string? ImageUrl { get; private set; }
        public SupplyChannel SupplyChannel { get; private set; }
        public string? SourceReferenceId { get; private set; } // اگر از سیدکاوا بیاد
        public string? TransportType { get; private set; }

        // وضعیت
        public OfferingStatus Status { get; private set; }
        public bool IsDeleted { get; private set; }

        private Offering() { } // برای EF Core

        private Offering(
          long id,
            long supplierId,
           long prodcutId,
            QualityGrade qualityGrade,
            int packagingTypeId,
            Weight totalWeight,
            Weight minimumOrderWeight,
            Money basePrice,
            int deliveryTimeInDays,
            SupplyChannel supplyChannel,
            DateTime? expiryDate = null,
            string? description = null,
            long? supplierBrokerId = null)
        {
            Id = id;
            SupplierId = supplierId;
            SupplierBrokerId = supplierBrokerId;
            ProductId = prodcutId;
            QualityGrade = qualityGrade;
            PackagingTypeId = packagingTypeId;
            TotalWeight = totalWeight;
            SoldWeight = Weight.Create(0, totalWeight.Unit);
            ReservedWeight = Weight.Create(0, totalWeight.Unit);
            MinimumOrderWeight = minimumOrderWeight;
            BasePrice = basePrice;
            DeliveryTimeInDays = deliveryTimeInDays;
            SupplyChannel = supplyChannel;
            ExpiryDate = expiryDate;
            Description = description;
            CreatedAt = DateTime.UtcNow;
            Status = OfferingStatus.Draft;
            IsDeleted = false;

            AddDomainEvent(new OfferingCreatedEvent(Id, SupplierId, TotalWeight, BasePrice));
        }

        public static Offering Create(
            long id,
            long supplierId,
           long prodcutId,
            QualityGrade qualityGrade,
            int packagingTypeId,
            Weight totalWeight,
            Weight minimumOrderWeight,
            Money basePrice,
            int deliveryTimeInDays,
            SupplyChannel supplyChannel,
            DateTime? expiryDate = null,
            string? description = null,
            long? supplierBrokerId = null)
        {
            return new Offering(
                id,
                supplierId,
               
              prodcutId,
                qualityGrade,
                packagingTypeId,
                totalWeight,
                minimumOrderWeight,
                basePrice,
                deliveryTimeInDays,
                supplyChannel,
                expiryDate,
                description,
                supplierBrokerId);
        }
        // متدهای Domain
        public void Approve(long? brokerId = null)
        {
            if (Status != OfferingStatus.Draft)
                throw new InvalidOperationException("فقط عرضه‌های پیش‌نویس قابل تایید هستند");

            Status = OfferingStatus.Available;
            BrokerApprovedAt = DateTime.UtcNow;
            SupplierBrokerId = brokerId;
        }

 

        public Result Reserve(Weight weight)
        {
            if (Status != OfferingStatus.Available && Status != OfferingStatus.PartiallyReserved)
             
            return Result.Failure(OfferingErrors.OfferingNotReservable(Status.ToString()));

            

            if (weight > AvailableWeight)
               return Result.Failure(OfferingErrors.InsufficientWeight(AvailableWeight.Value));


            if (weight < MinimumOrderWeight)
                 return Result.Failure(OfferingErrors.MinimumOrder(MinimumOrderWeight.Value));
            
            ReservedWeight = ReservedWeight.Add(weight);

            if (AvailableWeight.Value == 0)
                Status = OfferingStatus.FullyReserved;
            else
                Status = OfferingStatus.PartiallyReserved;

            AddDomainEvent(new OfferingReservedEvent(Id, weight, ReservedWeight));
            return Result.Success(Id);
        }

        public Result ConfirmSale(Weight weight)
        {
            if (weight > ReservedWeight)
             return Result.Failure(OfferingErrors.MoreConfrimWeight(ReservedWeight.Value));

            ReservedWeight = ReservedWeight.Subtract(weight);
            SoldWeight = SoldWeight.Add(weight);

            if (AvailableWeight.Value == 0 && ReservedWeight.Value == 0)
                Status = OfferingStatus.Sold;
            else if (ReservedWeight.Value > 0)
                Status = OfferingStatus.PartiallyReserved;
            else
                Status = OfferingStatus.Available;
            return Result.Success(Id);
        }
        public void MarkAsAggregated(long parentOfferingId)
        {
            if (Status != OfferingStatus.Draft && Status != OfferingStatus.PendingApproval)
                throw new InvalidOperationException("فقط عرضه‌های اولیه قابل تجمیع هستند.");

            ParentOfferingId = parentOfferingId;
            Status = OfferingStatus.Aggregated;
        }

        // رفتار: تأیید و ارسال به تابلو
        public void ApproveAndMoveToBoard(string tradingSymbol, DateTime auctionStartTime)
        {
            if (IsAggregated)
                throw new InvalidOperationException("عرضه تجمیع‌شده مستقیماً روی تابلو نمی‌رود.");

            TradingSymbol = tradingSymbol;
            AuctionStartTime = auctionStartTime;
            Status = OfferingStatus.ReadyForBoard;
        }
        public Result CancelReservation(Weight weight)
        {
            if (weight > ReservedWeight)
                return Result.Failure(OfferingErrors.CancelReservation(ReservedWeight.Value));

            
            ReservedWeight = ReservedWeight.Subtract(weight);

            if (ReservedWeight.Value == 0)
                Status = OfferingStatus.Available;
            else
                Status = OfferingStatus.PartiallyReserved;
            return Result.Success(Id);
        }

        public Result MarkAsExpired()
        {
            if (Status == OfferingStatus.Sold || Status == OfferingStatus.Canceled)
              
            return Result.Failure(OfferingErrors.NotExpired(OfferingStatus.Expired.ToString()));

            Status = OfferingStatus.Expired;
            return Result.Success(Id);
        }

        public Result Cancel()
        {
            if (Status == OfferingStatus.Sold)
             return Result.Failure(OfferingErrors.NotAllowSealdOfferSaled(OfferingStatus.Sold.ToString()));

            if (ReservedWeight.Value > 0)
              return Result.Failure(OfferingErrors.NotAllowSealdReservedOffer(OfferingStatus.PartiallyReserved.ToString()));

            Status = OfferingStatus.Canceled;
            return Result.Success(Id);
        }

        public void SoftDelete()
        {
            IsDeleted = true;
        }
    }
}
