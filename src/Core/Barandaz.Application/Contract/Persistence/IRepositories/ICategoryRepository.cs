using Barandaz.Domian.Category;
using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.Contract.Persistence.IRepositories
{
    public interface ICategoryRepository : IRepository<Domian.Category.Category , CategoryId>
    {
        Task<bool> ExistWithName_ParentId(string name, long? parentId);
    }
}
