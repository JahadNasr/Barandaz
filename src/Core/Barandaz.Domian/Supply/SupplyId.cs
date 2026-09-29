using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Supply
{
    public sealed record SupplyId
    {
        public long Value { get; }

        private SupplyId(long value) => Value = value;

        public static SupplyId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "SupplyId must be positive.");
            return new SupplyId(value);
        }

        public static SupplyId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
