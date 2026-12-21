using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Wikimedia.HttpClients.Abstract;
using Soenneker.Wikimedia.OpenApiClientUtil.Abstract;
using Soenneker.Wikimedia.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Wikimedia.OpenApiClientUtil;

/// <inheritdoc cref="IWikimediaOpenApiClientUtil" />
public sealed class WikimediaOpenApiClientUtil : IWikimediaOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<WikimediaOpenApiClient> _client;

    public WikimediaOpenApiClientUtil(IWikimediaOpenApiHttpClient httpClientProvider)
    {
        _client = new AsyncSingleton<WikimediaOpenApiClient>(httpClientProvider, static async (state, token) =>
        {
            var clientProvider = (IWikimediaOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new WikimediaOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<WikimediaOpenApiClient> Get(CancellationToken cancellationToken = default)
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
