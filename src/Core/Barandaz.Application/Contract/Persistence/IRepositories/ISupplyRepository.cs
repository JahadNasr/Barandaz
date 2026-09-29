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
        Task<Result<Supply.Supply?>> GetByIdAsync(SupplyId id, CancellationToken ct = default);
        Task<Result> AddAsync(Supply.Supply user, CancellationToken ct = default);
    }
}
