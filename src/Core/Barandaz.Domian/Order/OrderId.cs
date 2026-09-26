using Barandaz.Domian.Framework;
using Barandaz.Domian.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Order
{
    public sealed record UserIdOrderId
    {
        public long Value { get; }

        private OrderId(long value) => Value = value;

        public static OrderId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "OrderId must be positive.");
            return new OrderId(value);
        }

        public static OrderId Empty => new(0);

        public override string ToString() => Value.ToString();
    }

}
