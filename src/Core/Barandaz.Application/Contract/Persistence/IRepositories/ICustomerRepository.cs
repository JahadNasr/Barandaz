using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.IRepositories
{
    public interface ICustomerRepository : IRepository<Domian.Customer.Customer , CustomerId>
    {
        Task<Domian.Customer.Customer> GetByUserIdAsync(UserId userId, CancellationToken ct = default);
    }
}
