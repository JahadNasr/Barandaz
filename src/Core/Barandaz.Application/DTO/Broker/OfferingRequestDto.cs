using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Broker
{
    public class OfferingRequestDto
    {
        public long OfferingId { get; set; }
        public long SupplierId { get; set; }
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal BasePrice { get; set; }
    }
}
