using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Equibles.HttpClients.Abstract;

/// <summary>
/// Provides a cached HTTP client authenticated with the Equibles API key.
/// </summary>
public interface IEquiblesOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets or initializes the client. The service owns its lifetime.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
