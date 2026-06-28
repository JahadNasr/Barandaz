using Barandaz.Application.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Users
{
    public sealed class CurrentUserService : ICurrentUserService
    {
       
        public string? UserName => "Admin";

        public bool IsAuthenticated => true;

        long ICurrentUserService.UserId => 1;
    }
}
