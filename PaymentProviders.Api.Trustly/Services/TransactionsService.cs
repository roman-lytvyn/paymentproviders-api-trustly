using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class TransactionsService
{
    private readonly TrustlyTransport _transport;

    internal TransactionsService(TrustlyTransport transport) => _transport = transport;

    /// <summary>Cancel transaction. Cancels an existing transaction that has not yet been processed. A cancellation should be issued as soon as you know the transaction will not be completed. A Deferred or Instant payment transaction can only be canceled before the payment processing cut-off time. If the Cancel request returns an error, a Refund call should be executed instead. Additionally, this endpoint can be used to cancel a Bank Authorization when a user revokes access to their bank from your application. If the bank authorization transaction is voided, further <c>/capture</c> or <c>/deposit</c> requests using the canceled transaction will not be permitted. Any outstanding transactions with a <c>pending</c> status related to the bank authorization will remain unchanged and must be canceled individually if necessary.</summary>
    public Task<TrustlyResponse<Transaction>> CancelAsync(string transactionId, TransactionsCancelRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Cancel(transactionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Capture transaction. Capture collects money amounts (minimum of 0.99) from a customer bank account of a previously authorized transaction. This operation creates a new transaction called a Capture transaction. It is linked to the payment you are partially or fully capturing. You can issue multiple capture requests against a single Authorization. However, the sum of these captures must be less than or equal to what is allowed by the authorized payment. Ensure you also implement an Event Notification Handler to get transaction status updates. Although the splitToken field is optional at the API level, if you are using 'guaranteed' payments, omitting this field will result in a Fail event. When providing a splitToken, be sure the string is URL encoded. &gt; Note for Money Transfer &gt; If your application is configured for "Money Transfer" many properties in the <c>beneficiary</c> and <c>beneficiaryAccount</c> objects will be required. &gt; See Send money for more details.</summary>
    public Task<TrustlyResponse<Transaction>> CaptureAsync(string transactionId, TransactionsCaptureRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Capture(transactionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Deposit transaction. Deposit sends money amounts (minimum of 0.99) to a customer bank account of a previously authorized Disbursement or Deferred transaction. This operation creates a new transaction called a Deposit transaction. It is linked to the disbursement payment. You can create multiple Deposit transactions against a single Disbursement or Deferred Authorization so long as the amount doesn't exceed the total of the Authorization. Ensure you also implement an Event Notification Handler to get transaction status updates.</summary>
    public Task<TrustlyResponse<Transaction>> DepositAsync(string transactionId, TransactionsDepositRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Deposit(transactionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Establish a new transaction for authorization. This endpoint creates a new unauthorized transaction and returns a URL to be provided for a user to authorize the transaction. After the user has authorized the transaction with a bank, the transaction can be used with other Trustly APIs to retrieve account data or process payments. For more details and descriptions of the fields supported by this endpoint see Establish Data object. &gt; Note for Money Transfer &gt; If your application is configured for "Money Transfer" many properties in the <c>customer</c>, <c>beneficiary</c> and <c>beneficiaryAccount</c> objects will be required. &gt; See Send money for more details.</summary>
    public Task<TrustlyResponse<EstablishData>> EstablishAsync(TransactionsEstablishRequest? request = null, TransactionsEstablishOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Establish(request, TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get transactions. Returns a list of transactions. It can be paged and filtered by appending arguments to the query string of the request.</summary>
    public Task<TrustlyResponse<TransactionsListTransactionsResponse200>> ListAsync(TransactionsListOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.List(TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Preauthorize transaction. The Preauthorize API allows the merchant to pre-authorize one or more captures up to the total pre-authorized amount on a pre-authorized period interval in hours. Captures after the pre-authorized period interval are treated as normal Captures (will need to pass the full balance and risk analysis to be guaranteed).</summary>
    public Task<TrustlyResponse<Transaction>> PreAuthorizeAsync(string transactionId, TransactionsPreAuthorizeRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.PreAuthorize(transactionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Reclaim transaction. Reclaims a previously completed Deposit transaction (minimum of 0.99). You can optionally reclaim partially. You can do so as many times as you wish until the entire deposited amount has been reclaimed. A Deposit transaction can only be reclaimed after the transaction has been processed and completed. Ensure you also implement an event notification handler to get transaction status updates.</summary>
    public Task<TrustlyResponse<Transaction>> ReclaimAsync(string transactionId, TransactionsReclaimRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Reclaim(transactionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Refresh a transaction. Refresh allows for data associated with a transaction to be updated to the most recent available.</summary>
    public Task<TrustlyResponse<TransactionsPostTransactionsRefreshResponse200>> RefreshAsync(string transactionId, TransactionsRefreshRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Refresh(transactionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Refund transaction. Refunds a previously completed Capture or Instant transaction (minimum of 0.99). You can optionally refund partially. You can do so as many times as you wish until the entire collected amount has been refunded. A *Capture* or *Pay* transaction can only be refunded after the bank money collection has been processed and completed. Ensure you also implement an Event Notification Handler to get transaction status updates.</summary>
    public Task<TrustlyResponse<Transaction>> RefundAsync(string transactionId, TransactionsRefundRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Refund(transactionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a transaction. This endpoint allows you to retrieve comprehensive details about a transaction using its unique identifier <c>transactionId</c>. The response includes key transaction information, such as the transaction status, as well as amounts, and account details for payment or authorization transactions. This endpoint is useful for checking the current state of a transaction or verifying transaction information after processing.</summary>
    public Task<TrustlyResponse<Transaction>> GetAsync(string transactionId, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Get(transactionId, _transport.Headers(requestOptions), cancellationToken));
}
