using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Board
{
    public class BoardOfferingDto
    {
        public string Id { get; set; }

        public string ProductName { get; set; }

        public decimal TotalWeight { get; set; }

        public string Unit { get; set; }

        public decimal BasePrice { get; set; }

        public string SupplierName { get; set; }

        public DateTime CreationDate { get; set; }

        public OfferingStatus Status { get; set; }
    }
}
