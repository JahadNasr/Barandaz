using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.EscrowAccount
{
    public sealed record EscrowAccountId
    {
        public long Value { get; }

        private EscrowAccountId(long value) => Value = value;

        public static EscrowAccountId From(long value)
        {
            if (value <= 0)
              
            throw new DomainValidationException(ErrorCodes.InvalidId, "EscrowAccount ID must be greater than zero.");
            return new EscrowAccountId(value);
        }

        public static EscrowAccountId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
