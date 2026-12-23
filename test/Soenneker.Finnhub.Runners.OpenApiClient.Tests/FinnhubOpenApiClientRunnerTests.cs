using Soenneker.Tests.HostedUnit;

namespace Soenneker.Finnhub.Runners.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FinnhubOpenApiClientRunnerTests : HostedUnitTest
{
    public FinnhubOpenApiClientRunnerTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
