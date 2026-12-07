using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using Refit;

namespace PaymentProviders.Api.Trustly.Services.Api;

internal interface ITrustlyAccountsApi
{
    [Post("/feedback")]
    Task<ApiResponse<AccountsPostAccountFeedbackResponse200>> PostFeedback([Body] AccountsPostFeedbackRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/accounts/tokenize")]
    Task<ApiResponse<AccountsPostAccountsTokenizeVerifyAccountResponse200>> Tokenize([Body] AccountsTokenizeRequest? request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/accounts/verify")]
    Task<ApiResponse<FinancialInstitutionAccount>> Verify([Body] AccountsVerifyRequest? request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
