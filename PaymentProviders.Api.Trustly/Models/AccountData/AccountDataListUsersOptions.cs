using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>AccountData.ListUsersAsync</c>.</summary>
public class AccountDataListUsersOptions
{
    /// <summary>A field in the API response to be expanded in order for more details to be provided (e.g. customer.segmentedName).</summary>
    /// <seealso cref="TransactionsTransactionIdPaymentPaymentProviderUserGetParametersExpandSchemaItems"/>
    public IEnumerable<string>? Expand { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .AddEach("expand", Expand)
            .Values;
}
