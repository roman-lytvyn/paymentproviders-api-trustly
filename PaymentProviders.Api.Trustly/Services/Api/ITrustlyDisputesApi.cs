using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using Refit;

namespace PaymentProviders.Api.Trustly.Services.Api;

internal interface ITrustlyDisputesApi
{
    [Post("/collections/recovery/dispute")]
    Task<ApiResponse<Transaction>> Create([Body] DisputesCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
