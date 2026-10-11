using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer
{
    public sealed class NationalCode : ValueObject
    {
        public string Value { get; }
        private NationalCode() { }
        private NationalCode(string code) 
        {
            Value = code;
        }

        public static NationalCode Create(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new NullReferenceException("کد ملی نمیتواند خاالی باشد .");
            if (!code.All(char.IsDigit) || code.Length is not 10)
                throw new InvalidOperationException("فرمت کد ملی اشتباه است .");
            return new NationalCode(code);
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
