using Barandaz.Domian.Broker;
using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Supply.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Supply
{
    public class Supply : AggregateRoot<SupplyId>
    {
        public long CustomerId { get; private set; }
        public long? BrokerId { get; private set; }
        public SupplyStatus SupplyStatus { get; private set; }
        public Address DeliveryLocation { get; private set; }
        public string Description { get; private set; } // توضیخات مربوط به محصولات و نحوه عرضه
        public DateTime DeliveryDeadline { get; set; } // مهلت تحویل بار
        public decimal MinOrder { get; private set; }
        public DateTime ExpireAt { get; private set; } // تاریخ انقضای عرضه
        public DateTime CreatedAt { get; private set; } // تاریخ ساخت عرضه 
        public DateTime ApprovedByBrokerAt { get; private set; } // تاریخ تایید توسط کارگزار
        public DateTime ApprovedByBankAt { get; private set; } // تاریخ تایید توسط بانک
        public DateTime OnBoardAt { get; private set; } // تاریخ رفتن بروی تابلو
        public string RejectionReason { get; private set; } // دلیل رد درخواست عرضه
        public string RevisionNotes { get; private set; } // یادداشت اصلاح
        public string CancelationReason { get; private set; } // دلیل کنسل کردن عرضه

        private readonly List<SupplyItem> _items;
        public IReadOnlyCollection<SupplyItem> Items => _items.AsReadOnly();
        public Money TotalAmount => Money.Create(_items.Sum(x => x.TotalPrice.Amount) , _items.First().UnitPrice.Currency);

        // navigation
        public Broker.Broker Broker { get; set; }


        private Supply() { }
        private Supply(
            SupplyId id , 
            long customerId,
            decimal minOrder , 
            string description,
            int expireMonthsCount, // تعداد ماه ها تا انقضا
            int deliveryMonthsCount, //تعداد ماه ها تا تحویل
            Address deliveryLocation , 
            List<SupplyItem> items

            ) 
        {
            Id = id;
            CustomerId = customerId;
            ExpireAt = DateTime.UtcNow.AddMonths(expireMonthsCount);
            DeliveryDeadline = DateTime.UtcNow.AddMonths(deliveryMonthsCount);
            SupplyStatus = SupplyStatus.Draft;
            MinOrder = minOrder;
            CreatedAt = DateTime.UtcNow;
            DeliveryLocation = deliveryLocation;
            _items = items;
            Description = description;
        }

        public static Result<Supply> Create(
            SupplyId id,
            long customerId,
            decimal minOrder,
            string description , 
            int expireMonthsCount, 
            int deliveryMonthsCount, 
            Address deliveryLocation , 
            List<SupplyItem> items
        )
        {
            if(id is null || customerId <= 0)
                return Result.Failure<Supply>(SupplyErrors.SupplyIdInvalidError());
            if(minOrder <= 0 || expireMonthsCount <= 0 || deliveryMonthsCount <= 0)
                return Result.Failure<Supply>(SupplyErrors.SupplyQuantityNegativeError());
            if(deliveryLocation is null)
                return Result.Failure<Supply>(SupplyErrors.SupplyAddressNullError());
            if (items is null || !items.Any())
                return Result.Failure<Supply>(SupplyErrors.SupplyItemNullError(id.Value, customerId));
            if (string.IsNullOrWhiteSpace(description))
                return Result.Failure<Supply>(SupplyErrors.SupplyDescriptionEmptyError(id.Value, customerId));

            Supply supply = new Supply(id, customerId, minOrder, description , expireMonthsCount, deliveryMonthsCount, deliveryLocation , items);
            supply.AddDomainEvent(new SupplyCreatedEvent(id.Value, customerId));
            return Result.Success(supply);
        }

        public Result SelectBroker(long brokerId)
        {
            if (SupplyStatus is not SupplyStatus.Draft)
                return Result.Failure(SupplyErrors.SupplyIsNotInDraftStatusError(Id.Value, CustomerId));
            if (brokerId <= 0)
                return Result.Failure(SupplyErrors.SupplyIdInvalidError());

            BrokerId = brokerId;
            SupplyStatus = SupplyStatus.PendingBrokerApproval;
            AddDomainEvent(new SupplyBrokerSelectedEvent(Id.Value, CustomerId, brokerId));
            return Result.Success();
        }

        public Result AddItem(SupplyItem item)
        {
            if(SupplyStatus is not SupplyStatus.Draft)
                return Result.Failure(SupplyErrors.SupplyIsNotInDraftStatusError(Id.Value, CustomerId));
            if (item is null)
                return Result.Failure(SupplyErrors.SupplyItemNullError(Id.Value, CustomerId));

            _items.Add(item);
            AddDomainEvent(new SupplyItemAddedEvent(Id.Value, CustomerId, item.Id));
            return Result.Success();
        }

        public Result RemoveItem(long itemId)
        {
            if (SupplyStatus is not SupplyStatus.Draft)
                return Result.Failure(SupplyErrors.SupplyIsNotInDraftStatusError(Id.Value, CustomerId));
            if (itemId <= 0)
                return Result.Failure(SupplyErrors.SupplyItemNullError(Id.Value, CustomerId));

            SupplyItem? find = _items.SingleOrDefault(x => x.Id == itemId);
            if (find is null)
                return Result.Failure(SupplyErrors.SupplyItemNotFoundError(Id.Value , CustomerId));

            _items.Remove(find);
            AddDomainEvent(new SupplyItemRemovedEvent(Id.Value, CustomerId, itemId));
            return Result.Success();
        }

        public Result ApprovedByBroker()
        {
            if (SupplyStatus is not SupplyStatus.PendingBrokerApproval)
                return Result.Failure(SupplyErrors.SupplyIsNotInPendingToBrokerApprovalStatusError(Id.Value , CustomerId));

            SupplyStatus = SupplyStatus.PendingBankApproval;
            AddDomainEvent(new SupplyApprovedByrokerEvent(Id.Value, CustomerId, BrokerId.Value));
            return Result.Success();
        }
        
        public Result RejectedByBroker(string reason)
        {
            if (SupplyStatus is not SupplyStatus.PendingBrokerApproval)
                return Result.Failure(SupplyErrors.SupplyIsNotInPendingToBrokerApprovalStatusError(Id.Value , CustomerId));

            SupplyStatus = SupplyStatus.RejectedByBroker;
            RejectionReason = reason;
            AddDomainEvent(new SupplyRejectedByBrokerEvent(Id.Value, CustomerId, BrokerId.Value , reason));
            return Result.Success();
        }

        public Result RequestRevision(string revision)
        {
            if (SupplyStatus is not SupplyStatus.PendingBrokerApproval)
                return Result.Failure(SupplyErrors.SupplyIsNotInPendingToBrokerApprovalStatusError(Id.Value, CustomerId));
            if (string.IsNullOrWhiteSpace(revision))
                return Result.Failure(SupplyErrors.SupplyRevisionIsNullOrEmptyError(Id.Value , CustomerId , BrokerId.Value));

            SupplyStatus = SupplyStatus.NeedsRevision;
            RevisionNotes = revision;
            AddDomainEvent(new SupplyRevisionNeedsByBrokerEvent(Id.Value, CustomerId, BrokerId.Value, revision));
            return Result.Success();
        }

        public Result ApprovedByBank()
        {
            if (SupplyStatus is not SupplyStatus.PendingBankApproval)
                return Result.Failure(SupplyErrors.SupplyIsNotInPendingToBankApprovalStatusError(Id.Value , CustomerId , BrokerId.Value));

            SupplyStatus = SupplyStatus.Approved;
            AddDomainEvent(new SupplyApprovedByBankEvent(Id.Value, CustomerId, BrokerId.Value));
            return Result.Success();
        }
        
        public Result ApprovedByBank(string reason)
        {
            if (SupplyStatus is not SupplyStatus.PendingBankApproval)
                return Result.Failure(SupplyErrors.SupplyIsNotInPendingToBankApprovalStatusError(Id.Value , CustomerId , BrokerId.Value));

            SupplyStatus = SupplyStatus.Approved;
            AddDomainEvent(new SupplyRejectedByBankEvent(Id.Value, CustomerId, BrokerId.Value , reason));
            return Result.Success();
        }

        public Result Cancel(string cancelationReason)
        {
            if (string.IsNullOrWhiteSpace(cancelationReason))
                return Result.Failure(SupplyErrors.SupplyCancelationReasonIsNullOrEmptyError(Id.Value, CustomerId, BrokerId.Value));

            SupplyStatus = SupplyStatus.Cancelled;
            AddDomainEvent(new SupplyCanceledEvent(Id.Value, CustomerId, BrokerId.Value, cancelationReason));
            return Result.Success();
        }

        public Result OnBoard()
        {
            if (SupplyStatus is not SupplyStatus.Approved)
                return Result.Failure(SupplyErrors.SupplyIsNotInApprovedStatusError(Id.Value , CustomerId , BrokerId.Value));

            SupplyStatus = SupplyStatus.OnBoard;
            AddDomainEvent(new SupplyOnboardEvent(Id.Value, CustomerId, BrokerId.Value));
            return Result.Success();
        }
    }
}
