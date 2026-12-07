using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Identity.GetUserAsync</c>.</summary>
public class IdentityGetUserOptions
{
    /// <summary>A field in the API response to be expanded in order for more details to be provided. Supported values: * <c>segmentedName</c>: returns a segmented version of the name field returned in the response.</summary>
    public IEnumerable<string>? Expand { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .AddEach("expand", Expand)
            .Values;
}
