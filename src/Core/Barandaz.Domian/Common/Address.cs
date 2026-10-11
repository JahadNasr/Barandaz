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
        public string HomeAddress { get;}
        public string Province { get;}
        public string City { get;}

        private Address()
        {

        }

        private Address(string address , string province , string city)
        {
            HomeAddress = address;
            Province = province;
            City = city;
        }

        public static Address Create(string address , string province , string city)
        {
            if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(province) || string.IsNullOrWhiteSpace(city))
                throw new NullReferenceException("ادرس نا معتبر");
            return new Address(address , province , city);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return HomeAddress ;
            yield return Province ;
            yield return City ;
        }
    }
}
