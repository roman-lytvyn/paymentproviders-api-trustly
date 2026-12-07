using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class AccountDataService
{
    private readonly TrustlyTransport _transport;

    internal AccountDataService(TrustlyTransport transport) => _transport = transport;

    /// <summary>Get account activity summary. Returns summarized and aggregated information about an account such as deposits, withdrawals and balances for various time periods. Warning Please wait to receive the DataReady event before calling this endpoint. Requests to this endpoint made prior to receiving the DataReady event can result in partial data being returned.</summary>
    public Task<TrustlyResponse<AccountDataGetTransactionAccountSummaryResponse200>> GetSummaryAsync(string transactionId, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountDataApi.GetSummary(transactionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get account balance. Retrieves the details of an Account that was authorized for a Transaction. You need only supply the unique transactionId that was returned as part of a bank authorization. This is a restricted API and must be approved for usage by the Trustly Compliance team. Note This endpoint retrieves data for the account selected during the Lightbox flow, which is already available once authorization completes. Waiting for the DataReady event is not required to call this endpoint — DataReady signals completion of data retrieval for non-selected accounts and full account activity, not the selected account's balance. Note for International Financial Institutions In some geographies the <c>Account</c> object in the response for this API may contain additional properties. For example, the <c>taxId</c> returned for accounts from Brazilian institutions.</summary>
    public Task<TrustlyResponse<AccountDataGetTransactionsAccountBalanceResponse200>> GetBalanceAsync(string transactionId, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountDataApi.GetBalance(transactionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get account users. This endpoint retrieves users' information from an Authorized Bank transaction. Warning Please wait to receive the DataReady event before calling this endpoint. Requests to this endpoint made prior to receiving the DataReady event can result in partial data being returned.</summary>
    public Task<TrustlyResponse<FIUser>> ListUsersAsync(string transactionId, AccountDataListUsersOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountDataApi.ListUsers(transactionId, TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List all accounts. Returns a list of all user-selected accounts associated with a given authorization transaction. Warning Please wait to receive the DataReady event before calling this endpoint. Requests to this endpoint made prior to receiving the DataReady event can result in partial data being returned.</summary>
    public Task<TrustlyResponse<AccountDataListSelectedAccountsResponse200>> ListAccountsAsync(string transactionId, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountDataApi.ListAccounts(transactionId, _transport.Headers(requestOptions), cancellationToken));
}
