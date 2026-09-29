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
    public interface IUserRepository
    {
        Task<Result<User.User?>> GetByIdAsync(UserId id, CancellationToken ct = default);
        Task<Result<User.User?>> GetByPhoneNumberAsync(Phone phone, CancellationToken ct = default);
        Task<Result<User.User?>> GetByRefrshTokenAsync(string token, CancellationToken ct = default);
        Task<Result> AddAsync(User.User user, CancellationToken ct = default);
    }
}
