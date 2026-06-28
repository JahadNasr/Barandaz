using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Barandaz.Application.Contract.Persistence
{
    public interface IApplicationDbContext
    {
        DbSet<T> Set<T>() where T : class;
    }
}
