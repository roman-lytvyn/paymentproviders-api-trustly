using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Customers.ListAsync</c>.</summary>
public class CustomersListOptions
{
    /// <summary>The externalId that was passed when the Customer record was created.</summary>
    public string? ExternalId { get; set; }

    /// <summary>The identifier of the Customer to be retrieved.</summary>
    public string? CustomerId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("externalId", ExternalId)
            .Add("customerId", CustomerId)
            .Values;
}
