using Barandaz.Application.Contract.Persistence.IRepositories;
using Barandaz.Domian;
using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.IRepositories
{
    public interface IUserRepository : IRepository<User.User , UserId>
    {
        Task<User.User?> GetByPhoneNumberAsync(Phone phone, CancellationToken ct = default);
    }
}
