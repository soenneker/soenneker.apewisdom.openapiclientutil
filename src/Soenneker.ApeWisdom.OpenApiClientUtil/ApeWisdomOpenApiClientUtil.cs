using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.ApeWisdom.HttpClients.Abstract;
using Soenneker.ApeWisdom.OpenApiClientUtil.Abstract;
using Soenneker.ApeWisdom.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.ApeWisdom.OpenApiClientUtil;

public sealed class ApeWisdomOpenApiClientUtil : IApeWisdomOpenApiClientUtil
{
    private readonly AsyncSingleton<ApeWisdomOpenApiClient> _client;

    public ApeWisdomOpenApiClientUtil(IApeWisdomOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<ApeWisdomOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new ApeWisdomOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<ApeWisdomOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
