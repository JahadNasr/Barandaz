using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Broker
{
    public class BrokerProfileDto
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public int CountOfActiveOfferings { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal LockedCredit { get; set; }
    }
}
