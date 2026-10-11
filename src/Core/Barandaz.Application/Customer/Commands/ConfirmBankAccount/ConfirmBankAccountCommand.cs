using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.ConfirmBankAccount
{
    public class ConfirmBankAccountCommand : IRequest<Result>
    {
        public long CustomerId { get; set; }
    }
}
