using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Category
{ 
    public sealed record CategoryId
    {
        public long Value { get; }

        private CategoryId(long value) => Value = value;

        public static CategoryId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "CategoryId must be positive.");
            return new CategoryId(value);
        }

        public static CategoryId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
