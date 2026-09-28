using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Common
{
    public sealed class Email : ValueObject
    {
        public string Value { get; } = string.Empty;

        private Email() { }
        private Email(string address) 
        {
            Value = address;
        }

        public  static Email Create(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new NullReferenceException("ادرس ایمیل نمیتواند خالی باشد");
            return new Email(address);
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            throw new NotImplementedException();
        }
    }
}
