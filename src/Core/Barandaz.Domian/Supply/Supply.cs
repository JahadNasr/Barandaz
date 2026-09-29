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
        public long BrokerId { get; private set; }
        public SupplyStatus SupplyStatus { get; private set; }
        public Address DeliveryLocation { get; private set; }
        public DateTime DeliveryDeadline { get; set; } // مهلت تحویل بار
        public decimal MinOrder { get; private set; }
        public DateTime ExpireAt { get; private set; } // تاریخ انقضای عرضه
        public DateTime CreatedAt { get; private set; } // تاریخ ساخت عرضه 
        public DateTime ApprovedByBrokerAt { get; private set; } // تاریخ تایید توسط کارگزار
        public DateTime ApprovedByBankAt { get; private set; } // تاریخ تایید توسط بانک
        public DateTime OnBoardAt { get; private set; } // تاریخ رفتن بروی تابلو
        public string RejectionReason { get; private set; } // دلیل رد درخواست عرضه
        public string RevisionNotes { get; private set; } // یادداشت اصلاح

        private readonly List<SupplyItem> _items;
        public IReadOnlyCollection<SupplyItem> Items => _items.AsReadOnly();
        public Money TotalAmount => Money.Create(_items.Sum(x => x.TotalPrice.Amount) , _items.First().UnitPrice.Currency);


        private Supply() { }
        private Supply(
            SupplyId id , 
            long customerId,
            decimal minOrder , 
            int expireMonthsCount, // تعداد ماه ها تا انقضا
            int deliveryMonthsCount, //تعداد ماه ها تا تحویل
            Address deliveryLocation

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
        }

        public static Result<Supply> Create(
            SupplyId id,
            long customerId,
            decimal minOrder,
            int expireMonthsCount, 
            int deliveryMonthsCount, 
            Address deliveryLocation
        )
        {
            if(id is null || customerId <= 0)
                return Result.Failure<Supply>(SupplyErrors.SupplyIdInvalidError());
            if(minOrder <= 0 || expireMonthsCount <= 0 || deliveryMonthsCount <= 0)
                return Result.Failure<Supply>(SupplyErrors.SupplyQuantityNegativeError());
            if(deliveryLocation is null)
                return Result.Failure<Supply>(SupplyErrors.SupplyAddressNullError());

            Supply supply = new Supply(id, customerId, minOrder, expireMonthsCount, deliveryMonthsCount, deliveryLocation);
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

    }
}
