using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Broker.Events
{
    public record SupplySendToRevisionByBrokerEvent
        (
        long BrokerId , 
        long SupplyId , 
        string RevisionNeeds
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
