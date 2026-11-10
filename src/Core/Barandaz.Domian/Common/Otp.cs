using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Common
{
    public sealed class Otp : ValueObject
    {
        public string Code { get;}
        public DateTime ExpiredAt { get; }

        private Otp()
        {
            
        }

        private Otp(string code, DateTime expiredAt)
        {
            Code = code;
            ExpiredAt = expiredAt;
        }

        public static Otp Generate()
        {
            string code = new Random().Next(100000, 999999).ToString();
            DateTime expiredAt = DateTime.UtcNow.AddMinutes(2);

            return new Otp(code, expiredAt);
        }

        public bool IsExpired() => DateTime.UtcNow > ExpiredAt;
        public bool IsValid(string code) => code == Code || !IsExpired();

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Code;
            yield return ExpiredAt;
        }
    }
}
