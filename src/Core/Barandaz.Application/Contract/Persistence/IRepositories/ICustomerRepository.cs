using Barandaz.Domian.Customer;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.IRepositories
{
    public interface ICustomerRepository
    {
        Task<Result<Customer>> GetByUserIdAsync(long userId, CancellationToken ct = default);
    }
}
