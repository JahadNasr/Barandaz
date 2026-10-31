using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Broker
{
    public class BrokerOfferingDto
    {
        public string Id { get; set; }
        public string Product { get; set; }
        public decimal UnitPrice { get; set; }
        public string Quantity { get; set; }
        public OfferingStatus Status { get; set; }
        public string CustomerID { get; set; }
    }
}
