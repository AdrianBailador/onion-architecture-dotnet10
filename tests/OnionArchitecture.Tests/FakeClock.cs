using OnionArchitecture.Application;

namespace OnionArchitecture.Tests;

public sealed class FakeClock(DateOnly today) : IClock
{
    public DateOnly Today { get; } = today;
}
