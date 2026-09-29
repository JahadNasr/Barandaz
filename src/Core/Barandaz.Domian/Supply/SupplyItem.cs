using Barandaz.Domian.Common;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Supply
{
    public sealed class SupplyItem  : Entity<long>
    {
        public long ProductId { get; private set; }
        public decimal Quantity { get; private set; } // مقدار محصول عرضه شده بر حسب کیلو، تن یا تعداد
        public Money UnitPrice { get; private set; }
        public Money TotalPrice { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private SupplyItem() { }
        private SupplyItem(long id , long productId , decimal quantity , Money unitPrice , string description) 
        {
            Id = id;
            ProductId = productId;
            UnitPrice = unitPrice;
            TotalPrice = Money.Create(quantity * unitPrice.Amount, "IRR");
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<SupplyItem> Create(long id, long productId, decimal quantity, Money unitPrice, string description)
        {
            if(id <= 0 || productId <=0)
                return Result.Failure<SupplyItem>(SupplyErrors.SupplyIdInvalidError());
            if(quantity <= 0)
                return Result.Failure<SupplyItem>(SupplyErrors.SupplyQuantityNegativeError());
            if(unitPrice is null)
                return Result.Failure<SupplyItem>(SupplyErrors.SupplyMoneyNullError());

            return Result<SupplyItem>.Success(new SupplyItem(
                id , productId , quantity , unitPrice , description
                ));
        }
    }
}
