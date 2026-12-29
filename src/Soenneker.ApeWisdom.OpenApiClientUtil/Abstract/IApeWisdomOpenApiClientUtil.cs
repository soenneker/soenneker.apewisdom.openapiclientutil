using Soenneker.ApeWisdom.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.ApeWisdom.OpenApiClientUtil.Abstract;

/// <summary>
/// Provides the typed ApeWisdom API client backed by the shared HTTP client.
/// </summary>
public interface IApeWisdomOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets or initializes the client. The service owns its lifetime.</summary>
    ValueTask<ApeWisdomOpenApiClient> Get(CancellationToken cancellationToken = default);
}
