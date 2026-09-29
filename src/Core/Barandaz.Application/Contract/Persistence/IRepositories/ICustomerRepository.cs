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
        Task<Result<Customer.Customer?>> GetByIdAsync(CustomerId id, CancellationToken ct = default);
        Task<Result<Customer.Customer?>> GetByUserIdAsync(long userId, CancellationToken ct = default);
        Task<Result<Customer.Customer?>> GetByNationalCodeAsync(NationalCode nationalCode, CancellationToken ct = default);
        Task<Result<List<Customer.Customer>>> GetAllAsync(CancellationToken ct = default);
        Task<Result> AddAsync(Customer.Customer customer, CancellationToken ct = default);
    }
}
