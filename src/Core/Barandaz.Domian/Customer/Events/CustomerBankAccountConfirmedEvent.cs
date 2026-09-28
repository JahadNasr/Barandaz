using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer.Events
{
    public sealed record CustomerBankAccountConfirmedEvent
        (
            long id,
            long userId , 
            string shebaNumber
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
