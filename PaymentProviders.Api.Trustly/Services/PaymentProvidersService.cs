using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class PaymentProvidersService
{
    private readonly TrustlyTransport _transport;

    internal PaymentProvidersService(TrustlyTransport transport) => _transport = transport;

    /// <summary>List payment providers. Returns a list of payment providers, filtered by country. It can be paged and filtered by appending arguments to the query string of the request.</summary>
    public Task<TrustlyResponse<PaymentProvidersGetPaymentProvidersResponse200>> ListAsync(PaymentProvidersListOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentProvidersApi.List(TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
