using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.BrokerCredit.Events
{
    public record BrokerCreditIncreasededEvent
        (
            long Id , 
            long BorkerId , 
            decimal Amount , 
            decimal TotalCredit
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
