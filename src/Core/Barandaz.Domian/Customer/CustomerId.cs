using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer
{
    public sealed record CustomerId
    {
        public long Value { get; }

        private CustomerId(long value) => Value = value;

        public static CustomerId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "CustomerId must be positive.");
            return new CustomerId(value);
        }

        public static CustomerId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
