using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Broker
{
    public class BrokerDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public int CountOfAllBrokerage { get; set; }
        public int CountOfSuccessBrokerage { get; set; }
    }
}
