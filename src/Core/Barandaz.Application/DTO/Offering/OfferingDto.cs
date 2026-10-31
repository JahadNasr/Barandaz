using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Offering
{
    public class OfferingDto
    {
        public string ProductTypeName { get; set; }
        public string ProductId { get; set; }
        public decimal BasePrice { get; set; }
        public decimal totalWeight { get; set; }
        public decimal MinOrderQuantity { get; set; }
        public SupplyChannel Channel { get; set; }
        public int QualityStandardId { get; set; }
        public string QualityGradeName { get; set; }
        public string DeliveryProvince { get; set; }
        public string DeliveryCity { get; set; }
        public string DeliveryAddress { get; set; }
        public int deliveryTimeInDays { get; set; }
        public int PackageTypeId { get; set; }
    }
}
