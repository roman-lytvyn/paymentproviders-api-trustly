using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class CountriesService
{
    private readonly TrustlyTransport _transport;

    internal CountriesService(TrustlyTransport transport) => _transport = transport;

    /// <summary>List countries. Returns a list of all available products by country.</summary>
    public Task<TrustlyResponse<CountriesGetCountriesResponse200>> ListAsync(CountriesListOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CountriesApi.List(TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
