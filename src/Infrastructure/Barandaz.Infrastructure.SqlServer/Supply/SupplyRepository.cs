using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian.Framework;
using Barandaz.Domian.Supply;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Supply
{
    public class SupplyRepository : ISupplyRepository
    {
        private readonly BarandazDbContext _context;
        public SupplyRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Domian.Supply.Supply user, CancellationToken ct = default) => 
            await _context.AddAsync(user, ct);

        public async Task<Domian.Supply.Supply?> GetByIdAsync(SupplyId id, CancellationToken ct = default) =>
            await _context.Supplies.SingleOrDefaultAsync(x => x.Id.Value == id.Value);
    }
}
