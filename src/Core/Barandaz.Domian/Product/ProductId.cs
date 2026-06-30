using Barandaz.Domian.Framework;
using Barandaz.Domian.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Product
{
    public sealed record ProductId
    {
        public long Value { get; }

        private ProductId(long value) => Value = value;

        public static ProductId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "ProductId must be positive.");
            return new ProductId(value);
        }

        public static ProductId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
