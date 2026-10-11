using Barandaz.Domian.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface ICategoryRepository : IRepository<Category , CategoryId>
    {
    }
}
