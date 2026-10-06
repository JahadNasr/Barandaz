using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.BrokerCredit.Events
{
    public record BrokerCreditCreatedEvent
        (
            long Id,
            long BrokerId,
            decimal TotalCredit 
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
