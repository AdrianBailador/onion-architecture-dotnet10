using OnionArchitecture.Domain;
using OnionArchitecture.DomainServices;
using Xunit;

namespace OnionArchitecture.Tests;

public class DependencyRuleTests
{
    [Fact]
    public void Domain_does_not_reference_any_outer_ring()
    {
        var forbidden = new[]
        {
            "OnionArchitecture.DomainServices",
            "OnionArchitecture.Application",
            "OnionArchitecture.Infrastructure",
            "Microsoft.EntityFrameworkCore",
        };

        var referenced = typeof(Book).Assembly.GetReferencedAssemblies().Select(a => a.Name);

        Assert.DoesNotContain(referenced, name => forbidden.Any(f => name!.StartsWith(f)));
    }

    [Fact]
    public void Domain_services_do_not_reference_application_or_infrastructure()
    {
        var forbidden = new[]
        {
            "OnionArchitecture.Application",
            "OnionArchitecture.Infrastructure",
            "Microsoft.EntityFrameworkCore",
        };

        var referenced = typeof(BorrowingPolicy).Assembly.GetReferencedAssemblies().Select(a => a.Name);

        Assert.DoesNotContain(referenced, name => forbidden.Any(f => name!.StartsWith(f)));
    }
}
