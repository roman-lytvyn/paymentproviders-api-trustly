using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class PaymentsService
{
    private readonly TrustlyTransport _transport;

    internal PaymentsService(TrustlyTransport transport) => _transport = transport;

    /// <summary>List payments. Returns a list of transactions. It can be paged and filtered by appending arguments to the query string of the request.</summary>
    public Task<TrustlyResponse<PaymentsListPaymentsResponse200>> ListAsync(PaymentsListOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.List(TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve payment. Retrieves the details of a Payment. Supply the unique paymentId that was returned from your previous request, and Trustly will return the corresponding payment information.</summary>
    public Task<TrustlyResponse<Payment>> GetAsync(string paymentId, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Get(paymentId, _transport.Headers(requestOptions), cancellationToken));
}
