using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.CreditLine
{
    public sealed record CreditLineId
    {
        public long Value { get; }
        private CreditLineId(long value) => Value = value;

        public static CreditLineId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "CreditLine ID must be greater than zero.");
            return new CreditLineId(value);
        }

        public static CreditLineId Empty => new(0);
        public override string ToString() => Value.ToString();
    }
}
