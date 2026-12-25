using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Customers.CreateOrUpdateAsync</c>.</summary>
public class CustomersCreateOrUpdateOptions
{
    /// <summary>The externalId that was passed when the Customer record was created.</summary>
    public string? ExternalId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("externalId", ExternalId)
            .Values;
}
