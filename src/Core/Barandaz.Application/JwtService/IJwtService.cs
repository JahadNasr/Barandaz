using Barandaz.Domian.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Application.JwtService
{
    public interface IJwtService
    {
        public string GenerateAccessToken(User user);
        public Task<RefreshToken> GenerateRefreshToken(UserId id);
    }
}
