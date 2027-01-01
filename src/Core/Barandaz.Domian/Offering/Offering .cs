using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Barandaz.Domian.Broker;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Offering.Events;
using Barandaz.Domian.Product;

namespace Barandaz.Domian.Offering
{
    
    public sealed class Offering : AggregateRoot<OfferingId>
    {
        public string? TradingSymbol { get; private set; }
        // اطلاعات اصلی
        public CustomerId SupplierId { get; private set; }

        public long? ParentOfferingId { get; private set; } // برای عرضه‌های خرد که تجمیع شده‌اند
        public bool IsAggregated => ParentOfferingId.HasValue;
        public SettlementType Settlement { get; private set; }
        public CommissionPayer CommissionPayer { get; private set; }
        public Address DeliveryLocation { get; private set; }
        public DateTimeOffset? AuctionStartTime { get; private set; } // زمان شروع معامله روی تابلو
        public DateTimeOffset? AuctionEndTime { get; private set; }   // زمان پایان معامله

        public BrokerId? SupplierBrokerId { get; private set; }
        public ProductId ProductId { get; private set; }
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
        public ProductType ProductType { get; private set; }

        // وضعیت
        public OfferingStatus Status { get; private set; }
        public bool IsDeleted { get; private set; }

        public string? ModificationMessage { get; private set; }

        private Offering() { } // برای EF Core

        private Offering(
            OfferingId id,
            CustomerId supplierId,
            ProductId productId,
            QualityGrade qualityGrade,
            int packagingTypeId,
            Weight totalWeight,
            Weight minimumOrderWeight,
            Money basePrice,
            int deliveryTimeInDays,
            Address deliveryLocation , 
            SupplyChannel supplyChannel,
            ProductType productType,
            DateTime? expiryDate = null,
            string? description = null,
            BrokerId? supplierBrokerId = null)
        {
            Id = id;
            SupplierId = supplierId;
            SupplierBrokerId = supplierBrokerId;
            DeliveryLocation = deliveryLocation;
            ProductId = productId;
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
            ProductType = productType;

            AddDomainEvent(new OfferingCreatedEvent(Id, SupplierId.Value, TotalWeight, BasePrice));
        }

        public static Offering Create(
            OfferingId id,
            CustomerId supplierId,
            ProductId productId,
            QualityGrade qualityGrade,
            int packagingTypeId,
            Weight totalWeight,
            Weight minimumOrderWeight,
            Money basePrice,
            int deliveryTimeInDays,
            Address deliveryLOcation ,
            SupplyChannel supplyChannel,
            ProductType productType,
            DateTime? expiryDate = null,
            string? description = null,
            BrokerId? supplierBrokerId = null)
        {
            return new Offering(
                id,
                supplierId,
                productId,
                qualityGrade,
                packagingTypeId,
                totalWeight,
                minimumOrderWeight,
                basePrice,
                deliveryTimeInDays,
                deliveryLOcation ,
                supplyChannel,
                productType,
                expiryDate,
                description,
                supplierBrokerId);
        }

        // متدهای Domain
        public Result Approve(BrokerId? brokerId = null)
        {
            if (Status != OfferingStatus.Draft)
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));

            Status = OfferingStatus.Available;
            BrokerApprovedAt = DateTime.UtcNow;
            SupplierBrokerId = brokerId;

            return Result.Success();
        }

        public Result SelectSupplierBroker(BrokerId brokerId)
        {
            if (Status != OfferingStatus.PendingToBrokerApproval)
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));

            if (SupplierBrokerId is null)
                return Result.Failure(OfferingErrors.NotFound(Id.Value));

            if (SupplierBrokerId != brokerId)
                return Result.Failure(OfferingErrors.NotFound(Id.Value));

            BrokerApprovedAt = DateTime.UtcNow;
            Status = OfferingStatus.ApprovedByBroker;

            return Result.Success();
        }
        
        public Result RequestSupplierBroker(BrokerId brokerId)
        {
            if (!(Status == OfferingStatus.Draft || Status == OfferingStatus.ModificationRquirement))
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));

            SupplierBrokerId = brokerId;
            Status = OfferingStatus.PendingToBrokerApproval ;

            return Result.Success();
        }
        


        // ─── انتقال به تابلو (بعد از تأیید کارگزار) ─────────────────────
        public Result PublishToBoard()
        {
            if (Status != OfferingStatus.ApprovedByBroker)
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));

            Status = OfferingStatus.Available;
            return Result.Success();
        }

        // ─── لغو درخواست کارگزار (بازگشت به پیش‌نویس) ───────────────────
        public Result RevokeBrokerRequest()
        {
            if (Status != OfferingStatus.PendingToBrokerApproval)
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));

            SupplierBrokerId = null;
            Status = OfferingStatus.Draft;
            return Result.Success();
        }

        public Result Modify(Money basePrice , Weight totalWeight , Weight minorder , int deliveryDays)
        {
            if (Status != OfferingStatus.ModificationRquirement)
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));
            if(deliveryDays <= 0)
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));
            DeliveryTimeInDays = deliveryDays;
            BasePrice = basePrice;
            TotalWeight = totalWeight;
            MinimumOrderWeight = minorder;
            return Result.Success();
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
            return Result.Success();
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

            return Result.Success();
        }

        public Result MarkAsAggregated(long parentOfferingId)
        {
            if (Status != OfferingStatus.Draft && Status != OfferingStatus.PendingApproval)
                return Result.Failure(OfferingErrors.NotAggregatable(Status.ToString()));

            ParentOfferingId = parentOfferingId;
            Status = OfferingStatus.Aggregated;
            return Result.Success();
        }

        // رفتار: تأیید و ارسال به تابلو
        // پس از تایید کارگزار: انتشار روی تابلو با زمان پایان حراج
        public Result PublishToBoard(DateTimeOffset auctionEndTime)
        {
            if (Status != OfferingStatus.ApprovedByBroker && Status != OfferingStatus.Available)
                return Result.Failure(OfferingErrors.NotDraft(Status.ToString()));

            Status = OfferingStatus.Available;
            AuctionEndTime = auctionEndTime;
            return Result.Success();
        }

        public Result ApproveAndMoveToBoard(string tradingSymbol, DateTime auctionStartTime)
        {
            if (IsAggregated)
                return Result.Failure(OfferingErrors.AggregatedCannotMoveToBoard());

            TradingSymbol = tradingSymbol;
            AuctionStartTime = auctionStartTime;
            Status = OfferingStatus.ReadyForBoard;
            return Result.Success();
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

            return Result.Success();
        }

        public Result MarkAsExpired()
        {
            if (Status == OfferingStatus.Sold || Status == OfferingStatus.Canceled)
                return Result.Failure(OfferingErrors.NotExpired(Status.ToString()));

            Status = OfferingStatus.Expired;
            return Result.Success();
        }

        public Result Cancel()
        {
            if (Status == OfferingStatus.Sold)
                return Result.Failure(OfferingErrors.NotAllowSealdOfferSaled(Status.ToString()));

            if (ReservedWeight.Value > 0)
                return Result.Failure(OfferingErrors.NotAllowSealdReservedOffer(Status.ToString()));

            Status = OfferingStatus.Canceled;
            return Result.Success();
        }

        public Result SendToModifacation(string message)
        {
            if (Status == OfferingStatus.Sold)
                return Result.Failure(OfferingErrors.NotAllowSealdOfferSaled(Status.ToString()));

            if (ReservedWeight.Value > 0)
                return Result.Failure(OfferingErrors.NotAllowSealdReservedOffer(Status.ToString()));

            if(string.IsNullOrWhiteSpace(message))
                return Result.Failure(OfferingErrors.ModificationMessageEmpty(Status.ToString()));

            ModificationMessage = message;
            Status = OfferingStatus.ModificationRquirement;
            return Result.Success();
        }

        public void SoftDelete()
        {
            IsDeleted = true;
        }
    }

}
