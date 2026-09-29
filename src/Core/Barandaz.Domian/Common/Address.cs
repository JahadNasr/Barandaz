using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Common
{
    public sealed class Address : ValueObject
    {
        public string Value { get;}

        private Address(string value)
        {
            Value = value;
        }

        public static Address Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new NullReferenceException("ادرس نا معتبر");
            return new Address(value);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
