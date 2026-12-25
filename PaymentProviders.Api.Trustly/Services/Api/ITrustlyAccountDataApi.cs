using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using Refit;

namespace PaymentProviders.Api.Trustly.Services.Api;

internal interface ITrustlyAccountDataApi
{
    [Get("/transactions/{transactionId}/accountSummary")]
    Task<ApiResponse<AccountDataGetTransactionAccountSummaryResponse200>> GetSummary(string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{transactionId}/payment/paymentProvider/account/balance")]
    Task<ApiResponse<AccountDataGetTransactionsAccountBalanceResponse200>> GetBalance(string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{transactionId}/payment/paymentProvider/user")]
    Task<ApiResponse<FIUser>> ListUsers(string transactionId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{transactionId}/payment/paymentProvider/accounts")]
    Task<ApiResponse<AccountDataListSelectedAccountsResponse200>> ListAccounts(string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
