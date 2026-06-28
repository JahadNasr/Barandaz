using Barandaz.Domian.CreditLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface ICreditLineRepository
    {
        Task<CreditLine?> GetByIdAsync(long id, CancellationToken ct = default);
    }
}
