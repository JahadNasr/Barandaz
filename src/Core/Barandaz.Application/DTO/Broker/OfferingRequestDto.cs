using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Broker
{
    public class OfferingRequestDto
    {
        public string OfferingId { get; set; }
        public string SupplierId { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string UnitOfMeasure { get; set; }
        public string TotalWeight { get; set; }
        public decimal BasePrice { get; set; }
    }
}
