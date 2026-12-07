using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using Refit;

namespace PaymentProviders.Api.Trustly.Services.Api;

internal interface ITrustlyIdentityApi
{
    [Get("/transactions/{transactionId}/user")]
    Task<ApiResponse<User>> GetUser(string transactionId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{transactionId}/user/detail")]
    Task<ApiResponse<UserVerificationDetail>> GetUserDetails(string transactionId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transactions/{transactionId}/feedback")]
    Task<ApiResponse<Transaction>> UpdateUserStatus(string transactionId, [Body] IdentityUpdateUserStatusRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
