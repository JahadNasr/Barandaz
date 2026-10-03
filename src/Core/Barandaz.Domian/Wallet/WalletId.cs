using Barandaz.Domian.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Domian.Wallet
{
    public sealed record WalletId
    {
        public long Value { get; }

        private WalletId(long value) => Value = value;

        public static WalletId From(long value)
        {
            if (value <= 0)
                throw new DomainValidationException(ErrorCodes.InvalidId, "WalletId must be positive.");
            return new WalletId(value);
        }

        public static WalletId Empty => new(0);

        public override string ToString() => Value.ToString();
    }
}
