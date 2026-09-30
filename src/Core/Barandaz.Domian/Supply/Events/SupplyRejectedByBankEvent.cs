using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Supply.Events
{
    public sealed record SupplyRejectedByBankEvent
        (
        long id , 
        long customerId , 
        long brokerId , 
        string rejectionReason
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
