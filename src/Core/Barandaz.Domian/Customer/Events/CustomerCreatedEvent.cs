using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer.Events
{
    public sealed record CustomerCreatedEvent
        (
            long id , 
            long userId
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
