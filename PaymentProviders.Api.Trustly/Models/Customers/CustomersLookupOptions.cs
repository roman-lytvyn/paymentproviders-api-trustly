using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Customers.LookupAsync</c>.</summary>
public class CustomersLookupOptions
{
    /// <summary>User's phone number in ITU E.164 format.</summary>
    public string? Phone { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("phone", Phone)
            .Values;
}
