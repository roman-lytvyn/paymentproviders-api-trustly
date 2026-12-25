using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using Refit;

namespace PaymentProviders.Api.Trustly.Services.Api;

internal interface ITrustlyCustomersApi
{
    [Get("/customers")]
    Task<ApiResponse<CustomersGetCustomersResponse200>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customers")]
    Task<ApiResponse<CustomersPostCustomersResponse200>> CreateOrUpdate([Body] Customer? request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/{customerId}")]
    Task<ApiResponse<CustomersGetCustomersCustomerIdResponse200>> Get(string customerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customers/{customerId}")]
    Task<ApiResponse<CustomersPostCustomersCustomerIdResponse200>> Update(string customerId, [Body] Customer? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/lookup")]
    Task<ApiResponse<CustomerLookupResponse>> Lookup([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{transactionId}/payment/customer/verify")]
    Task<ApiResponse<VerifyCustomerGetVerifyCustomerResponse200>> GetVerification(string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
