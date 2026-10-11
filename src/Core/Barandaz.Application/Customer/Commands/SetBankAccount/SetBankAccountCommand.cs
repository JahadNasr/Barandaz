using Barandaz.Domian.Framework;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Customer.Commands.SetBankAccount
{
    public class SetBankAccountCommand : IRequest<Result>
    {
        public long CustomerId { get; set; }
        public string ShebaNumber { get; set; }
        public string CardNumber { get; set; }
        public string AccountHolderName { get; set; }
    }
}
