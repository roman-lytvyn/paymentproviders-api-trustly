using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Accounts.VerifyAsync</c>.</summary>
public class AccountsVerifyOptions
{
    /// <summary>A field in the API response to be expanded in order for more details to be provided (e.g. account.paymentProvider).</summary>
    public string? Expand { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("expand", Expand)
            .Values;
}
