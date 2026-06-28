using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.Caching
{
    public static class CacheOptions
    {
        private static readonly TimeSpan DefaultAbsoluteExpiration = TimeSpan.FromMinutes(1);

        public static DistributedCacheEntryOptions Create(TimeSpan? expiration = null)
        {
            return new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? DefaultAbsoluteExpiration
            };
        }
    }
}
