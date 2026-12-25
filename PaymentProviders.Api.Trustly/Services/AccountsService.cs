using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class AccountsService
{
    private readonly TrustlyTransport _transport;

    internal AccountsService(TrustlyTransport transport) => _transport = transport;

    /// <summary>Post account feedback. Utilize this endpoint to record feedback regarding the result of an ACH payment using the account information verified by Trustly during a Verification Transaction. This feedback data helps optimize account verification scores over time. It is required when using Trustly Connect. &gt; Note for Trustly Pay &gt; For apps using Trustly Pay, feedback should be provided on individual transactions rather than on the account. See <c>/transactions/{id}/feedback</c> for transaction-specific feedback details.</summary>
    public Task<TrustlyResponse<AccountsPostAccountFeedbackResponse200>> PostFeedbackAsync(AccountsPostFeedbackRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.PostFeedback(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Tokenize an account. Convert legacy ACH ABA routing and account numbers or an International Bank Account Number (IBAN) into a verified token to meet NACHA requirements.</summary>
    public Task<TrustlyResponse<AccountsPostAccountsTokenizeVerifyAccountResponse200>> TokenizeAsync(AccountsTokenizeRequest? request = null, AccountsTokenizeOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Tokenize(request, TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Verify an account. Allows for verification of most global accounts by passing in an account object containing either bank routing and account numbers or an IBAN.</summary>
    public Task<TrustlyResponse<FinancialInstitutionAccount>> VerifyAsync(AccountsVerifyRequest? request = null, AccountsVerifyOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountsApi.Verify(request, TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
