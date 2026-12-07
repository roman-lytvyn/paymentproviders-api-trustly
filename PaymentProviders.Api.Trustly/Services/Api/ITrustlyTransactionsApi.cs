using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using Refit;

namespace PaymentProviders.Api.Trustly.Services.Api;

internal interface ITrustlyTransactionsApi
{
    [Post("/transactions/{transactionId}/cancel")]
    Task<ApiResponse<Transaction>> Cancel(string transactionId, [Body] TransactionsCancelRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{transactionId}/capture")]
    Task<ApiResponse<Transaction>> Capture(string transactionId, [Body] TransactionsCaptureRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{transactionId}/deposit")]
    Task<ApiResponse<Transaction>> Deposit(string transactionId, [Body] TransactionsDepositRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/establish")]
    Task<ApiResponse<EstablishData>> Establish([Body] TransactionsEstablishRequest? request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions")]
    Task<ApiResponse<TransactionsListTransactionsResponse200>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{transactionId}/capture/preAuth")]
    Task<ApiResponse<Transaction>> PreAuthorize(string transactionId, [Body] TransactionsPreAuthorizeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{transactionId}/reclaim")]
    Task<ApiResponse<Transaction>> Reclaim(string transactionId, [Body] TransactionsReclaimRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{transactionId}/refresh")]
    Task<ApiResponse<TransactionsPostTransactionsRefreshResponse200>> Refresh(string transactionId, [Body] TransactionsRefreshRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{transactionId}/refund")]
    Task<ApiResponse<Transaction>> Refund(string transactionId, [Body] TransactionsRefundRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{transactionId}")]
    Task<ApiResponse<Transaction>> Get(string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
