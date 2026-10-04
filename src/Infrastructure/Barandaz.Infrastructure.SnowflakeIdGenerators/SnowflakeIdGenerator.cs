using IdGen;
using Barandaz.Application.Contract;

namespace Barandaz.Infrastructure.SnowflakeIdGenerators;

public class SnowflakeIdGenerator(IdGenerator generator)
    : IIdGenerator<long>
{
    public long GetId() => generator.CreateId();
}