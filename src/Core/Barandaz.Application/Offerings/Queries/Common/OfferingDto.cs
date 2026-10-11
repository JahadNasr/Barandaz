using Barandaz.Domian.Broker;
using Barandaz.Domian.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Offerings.Queries.Common
{
    public sealed class OfferingDto
    {
        public long Id { get; set; }
        // اطلاعات اصلی
        public CustomerId SupplierId { get; set; }
        public BrokerId? SupplierBrokerId { get; set; }
        public string ProductType { get; set; } = default!;
        public string QualityGrade { get; set; } = default!;
        public int PackagingTypeId { get; set; }

        // وزن و قیمت
        public decimal TotalWeight { get; set; }
        public decimal SoldWeight { get; set; }
        public decimal ReservedWeight { get; set; }
        public decimal AvailableWeight { get; set; }
        public decimal MinimumOrderWeight { get; set; }
        public decimal BasePrice { get; set; }
        public string WeightUnit { get; set; } = default!;
        public string Currency { get; set; } = default!;

        // زمان‌بندی
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int DeliveryTimeInDays { get; set; }
        public DateTime? BrokerApprovedAt { get; set; }

        // اطلاعات تکمیلی
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? SourceReferenceId { get; set; }
        public string? TransportType { get; set; }

        // وضعیت
        public string Status { get; set; } = default!;
        public bool IsDeleted { get; set; }
        public string SupplyChannel { get; set; } = default!;
    }
}
