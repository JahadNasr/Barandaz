using Barandaz.Domian.Framework;
using Barandaz.Domian.Supply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface ISupplyRepository
    {
        Task<Supply?> GetByIdAsync(SupplyId id, CancellationToken ct = default);
        Task AddAsync(Supply user, CancellationToken ct = default);
    }
}
