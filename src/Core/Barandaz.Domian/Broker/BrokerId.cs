using Barandaz.Domian.Framework;
using Barandaz.Domian.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Broker
{
    public sealed record BrokerId
    {
        public long Value { get; }

        private BrokerId(long value) => Value = value;

        public static BrokerId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "BrokerId must be positive.");
            return new BrokerId(value);
        }

        public static BrokerId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
