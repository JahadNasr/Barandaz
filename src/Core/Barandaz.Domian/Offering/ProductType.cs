using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Offering
{

    public sealed class ProductType : ValueObject
    {
        public long ProductId { get; private set; }
        public string Name { get; private set; }
        public string? HSCode { get; private set; }
        public ProductType()
        {
            
        }
        private ProductType(long productId, string name, string? hsCode)
        {
            if (productId <= 0)
                throw new ArgumentException("شناسه محصول نامعتبر است", nameof(productId));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("نام محصول نمی‌تواند خالی باشد", nameof(name));

            ProductId = productId;
            Name = name;
            HSCode = hsCode;
        }

        public static ProductType Create(long productId, string name, string? hsCode = null)
        {
            return new ProductType(productId, name, hsCode);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return ProductId;
            yield return Name;
            yield return HSCode;
        }

        public override string ToString() => Name;
    }
}
