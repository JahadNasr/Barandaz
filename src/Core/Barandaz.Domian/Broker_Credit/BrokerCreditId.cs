using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Validity
{
    public sealed record BrokerCreditId
    {
        public long Value { get; }

        private BrokerCreditId(long value) => Value = value;

        public static BrokerCreditId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "BrokerCreditId must be positive.");
            return new BrokerCreditId(value);
        }

        public static BrokerCreditId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
