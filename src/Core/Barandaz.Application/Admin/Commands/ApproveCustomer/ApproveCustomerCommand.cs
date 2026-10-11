using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Admin.Commands.ApproveCustomer
{
    public class ApproveCustomerCommand : IRequest<Result>
    {
        public long CustomerId { get; set; }
    }
}
