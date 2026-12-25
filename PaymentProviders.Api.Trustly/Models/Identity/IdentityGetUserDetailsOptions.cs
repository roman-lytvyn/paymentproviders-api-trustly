using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Identity.GetUserDetailsAsync</c>.</summary>
public class IdentityGetUserDetailsOptions
{
    /// <summary>A field in the API response to be expanded in order for more details to be provided. Supported values: * <c>verification</c>: returns human-readable reason rules and descriptions.</summary>
    public IEnumerable<string>? Expand { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .AddEach("expand", Expand)
            .Values;
}
