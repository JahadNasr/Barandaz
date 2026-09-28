using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Customer.Events
{
    public sealed record CustomerRoleChangedEvent
        (
            long id , 
            long userId , 
            string previouseRole, // نقش سابق 
            string newRole // نقش جدید
        ) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
