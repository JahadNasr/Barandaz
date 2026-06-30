using Barandaz.Domian.EscrowAccount;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{
    public sealed record OfferingId
    {
        public long Value { get; }

        private OfferingId(long value) => Value = value;

        public static OfferingId From(long value)
        {
            if (value <= 0)

                throw new DomainValidationException(ErrorCodes.InvalidId, "OfferingId ID must be greater than zero.");
            return new OfferingId(value);
        }

        public static OfferingId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
