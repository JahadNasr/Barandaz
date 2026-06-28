using IdGen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SnowflakeIdGenerators
{
    public class SnowflakeIdGenerator(IdGenerator generator) : Barandaz.Application.Contract.IIdGenerator<long>
    {
        private readonly IdGenerator _generator = generator;

        public long GetId()
        {
            return _generator.CreateId();
        }
    }
}
