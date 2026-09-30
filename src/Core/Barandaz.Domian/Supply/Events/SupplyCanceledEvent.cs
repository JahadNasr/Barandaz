using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Supply.Events
{
    public sealed record SupplyCanceledEvent
        (
        long id , 
        long customerId , 
        long BrokerId , 
        string cancelationReason
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
