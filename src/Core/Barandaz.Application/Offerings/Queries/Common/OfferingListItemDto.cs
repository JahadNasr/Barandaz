using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.Common
{
    public sealed class OfferingListItemDto
    {
        public long Id { get; set; }
        public CustomerId SupplierId { get; set; }
        public long? SupplierBrokerId { get; set; }

        public string ProductType { get; set; } = default!;
        public string QualityGrade { get; set; } = default!;
        public int PackagingTypeId { get; set; }

        public decimal TotalWeight { get; set; }
        public decimal AvailableWeight { get; set; }
        public decimal MinimumOrderWeight { get; set; }
        public decimal BasePrice { get; set; }

        public string WeightUnit { get; set; } = default!;
        public string Currency { get; set; } = default!;

        public int DeliveryTimeInDays { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public string Status { get; set; } = default!;
        public string SupplyChannel { get; set; } = default!;

        public string? ImageUrl { get; set; }
    }
}
