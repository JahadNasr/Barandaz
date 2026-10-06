using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.BrokerCredit.Events
{
    public record BrokerCreditUnlockedEvent
    (
        long Id,
        long BrokerId,
        long SupplyId,
        decimal Amount
    ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
