using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Transactions
{
    public sealed record TransactionId
    {
        public long Value { get; }

        private TransactionId(long value) => Value = value;

        public static TransactionId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "TransactionId must be positive.");
            return new TransactionId(value);
        }

        public static TransactionId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
