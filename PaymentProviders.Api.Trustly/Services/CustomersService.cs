using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class CustomersService
{
    private readonly TrustlyTransport _transport;

    internal CustomersService(TrustlyTransport transport) => _transport = transport;

    /// <summary>Get Customers. Retrieves a list of customers associated with the merchant account. Use this endpoint to view customer details relevant to your integration. Results can be filtered by either the <c>externalId</c> or <c>customerId</c> properties in order to retrieve the details of a single customer using the unique <c>externalId</c> that was provided during customer creation. Other filtering and paging capabilities are not supported at this time.</summary>
    public Task<TrustlyResponse<CustomersGetCustomersResponse200>> ListAsync(CustomersListOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.List(TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create or Update a Customer. Creates a new customer record in the merchant account. In cases when the customer was not created at the time an Authorization was established, use this endpoint to register customer details, such as name, email, and optional metadata, to support your integration. If an existing <c>customerId</c> or <c>externalId</c> is provided, the specified customer will be updated with any new or updated properties. To remove properties of an existing customer, set the property to <c>null</c>. Before using this endpoint, it may be helpful to call Get Customer by ID to obtain the relevant customer object.</summary>
    public Task<TrustlyResponse<CustomersPostCustomersResponse200>> CreateOrUpdateAsync(Customer? request = null, CustomersCreateOrUpdateOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.CreateOrUpdate(request, TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Customer by ID. Retrieves the details of a Customer using the unique <c>customerId</c> that was returned upon customer creation.</summary>
    public Task<TrustlyResponse<CustomersGetCustomersCustomerIdResponse200>> GetAsync(string customerId, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Get(customerId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Customer by ID. Updates the specified Customer by setting the values of the parameters on the customer object passed. Before calling this endpoint, it may be beneficial to call Get Customer by ID to obtain a Customer Object. Change the desired fields in the Customer object and then modify the object before calling the update endpoint with the modified object.</summary>
    public Task<TrustlyResponse<CustomersPostCustomersCustomerIdResponse200>> UpdateAsync(string customerId, Customer? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Look up whether a user is known to Trustly. Checks whether a user has previously used Trustly, based on one or more provided identifiers (email or phone). Merchants can use this endpoint without having to launch Trustly widget/lightbox. One such use case could be to use this endpoint early in the payment funnel — before the user reaches the payment selection screen — to determine whether to surface Trustly as the top payment option. A <c>true</c> response indicates the user is already familiar with Pay by Bank and is more likely to complete a Trustly-powered transaction. How it works: The lookup queries Trustly's user database across all stored identifiers. If any provided identifier matches a known Trustly user, <c>isInTrustlyNetwork</c> is returned as <c>true</c>. Authentication: Requests must be authenticated with HTTP Basic Auth using your <c>accessId</c> as the username and <c>accessKey</c> as the password.</summary>
    public Task<TrustlyResponse<CustomerLookupResponse>> LookupAsync(string email, CustomersLookupOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Lookup(TrustlyQuery.From(options?.ToQuery()).Add("email", email).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get customer verification data. Retrieves verification results for a given transaction. Returns a match result for each attribute compared.</summary>
    public Task<TrustlyResponse<VerifyCustomerGetVerifyCustomerResponse200>> GetVerificationAsync(string transactionId, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.GetVerification(transactionId, _transport.Headers(requestOptions), cancellationToken));
}
