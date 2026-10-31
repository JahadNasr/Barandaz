using Barandaz.Domian.Offering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.DTO.Customer
{
    public class CustomerModificationRequirementOfferingsDto
    {
        public string OfferingId { get; set; }
        public string BrokerId { get; set; }
        public string ProductName { get; set; }
        public string amount { get; set; }
        public DateTime createDate { get; set; }
        public OfferingStatus status { get; set; }
        public string Message { get; set; }
    }
}
