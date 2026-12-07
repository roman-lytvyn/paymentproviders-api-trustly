using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class DisputesService
{
    private readonly TrustlyTransport _transport;

    internal DisputesService(TrustlyTransport transport) => _transport = transport;

    /// <summary>Post a dispute. This endpoint allows you to recover a retail dispute. The response includes key transaction information, such as the transaction status, as well as amounts, and account details for payment or authorization transactions.</summary>
    public Task<TrustlyResponse<Transaction>> CreateAsync(DisputesCreateRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
