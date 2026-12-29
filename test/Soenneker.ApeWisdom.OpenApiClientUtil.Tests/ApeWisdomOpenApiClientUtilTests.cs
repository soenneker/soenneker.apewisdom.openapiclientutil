using System.Threading.Tasks;
using Soenneker.ApeWisdom.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.ApeWisdom.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class ApeWisdomOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IApeWisdomOpenApiClientUtil _openapiclientutil;

    public ApeWisdomOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IApeWisdomOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.Filter["all-stocks"].Page[2].ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/filter/all-stocks/page/2");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
