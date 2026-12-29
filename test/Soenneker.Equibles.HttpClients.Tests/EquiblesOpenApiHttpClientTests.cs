using System.Threading.Tasks;
using Soenneker.Equibles.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Equibles.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class EquiblesOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IEquiblesOpenApiHttpClient _httpclient;

    public EquiblesOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IEquiblesOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresBearerAuthentication()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://api.equibles.com/");
        await Assert.That(client.DefaultRequestHeaders.Authorization?.ToString()).IsEqualTo("Bearer eq_test");
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
