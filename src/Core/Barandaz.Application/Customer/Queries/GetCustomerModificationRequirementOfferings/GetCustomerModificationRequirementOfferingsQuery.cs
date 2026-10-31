using Barandaz.Application.DTO.Customer;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Queries.GetCustomerModificationRequirementOfferings
{
    public class GetCustomerModificationRequirementOfferingsQuery : IRequest<Result<List<CustomerModificationRequirementOfferingsDto>>>
    {
        public string UserId { get; set; }
    }
}
