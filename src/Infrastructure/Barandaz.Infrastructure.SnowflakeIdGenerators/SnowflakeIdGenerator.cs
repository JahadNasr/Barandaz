using IdGen;
using Barandaz.Application.Contract;

namespace Barandaz.Infrastructure.SnowflakeIdGenerators;

public class SnowflakeIdGenerator(IdGenerator generator)
    : Application.Contract.IIdGenerator<long>
{
    public long GetId() => generator.CreateId();
}