using Barandaz.Application.DTO.Offering;
using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Queries.GetCustomerOfferingById
{
    public class GetCustomerOfferingByIdQuery : IRequest<Result<OfferingDto>>
    {
        public string UserId { get; set; }
        public string OfferingId { get; set; }
    }
}
