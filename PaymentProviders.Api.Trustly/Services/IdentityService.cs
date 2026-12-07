using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Services;

public sealed partial class IdentityService
{
    private readonly TrustlyTransport _transport;

    internal IdentityService(TrustlyTransport transport) => _transport = transport;

    /// <summary>Get user. Retrieve the User object associated with the Trustly ID authorization transaction.</summary>
    public Task<TrustlyResponse<User>> GetUserAsync(string transactionId, IdentityGetUserOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdentityApi.GetUser(transactionId, TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get user verification details. Retrieve the verification results and details of a Trustly ID-enabled authorization transaction. The details returned by this endpoint are segmented into two lists: verifications and attributes. The verification objects contain the <c>name</c> and <c>result</c> of the verification as well as reason codes and reason descriptions corresponding to the results. If a verification includes a sanction screening and a match was returned, the results of the screening will also be included. If no <c>screeningResults</c> property is returned in the verification object, no match was returned. &gt;Note: Verifications are configured per application, check with your Trustly services team member for definitions of your configured verifications. The attribute objects contain metadata which describe how the property was verified and a list of <c>verification</c> objects which apply to the attribute.</summary>
    public Task<TrustlyResponse<UserVerificationDetail>> GetUserDetailsAsync(string transactionId, IdentityGetUserDetailsOptions? options = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdentityApi.GetUserDetails(transactionId, TrustlyQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update user status. This endpoint updates the status of a user by posting feedback data to Trustly for an authorized Identity transaction. This communicates to Trustly that the user associated with the transaction has been successfully registered in the merchant system, or that the user record has been voided and therefore will not be eligible for future payment transactions. To confirm a user was registered, set properties <c>status</c> to <c>4</c>, <c>subStatus</c> to <c>559</c> and <c>description</c> to <c>Registered</c>. To void a user who did not complete registration after completing the Trustly ID flow, set <c>status</c> to <c>13</c>, <c>subStatus</c> to <c>558</c> and <c>description</c> to <c>Known bad user</c>. for more information about Trustly ID, see Verify identity with Trustly ID.</summary>
    public Task<TrustlyResponse<Transaction>> UpdateUserStatusAsync(string transactionId, IdentityUpdateUserStatusRequest? request = null, TrustlyRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdentityApi.UpdateUserStatus(transactionId, request, _transport.Headers(requestOptions), cancellationToken));
}
