using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>PaymentProviders.ListAsync</c>.</summary>
public class PaymentProvidersListOptions
{
    /// <summary>2 character ISO Country code. There can be multiple instances of this query parameter to represent a list of countries.</summary>
    public string? Countries { get; set; }

    /// <summary>Filters out payment providers not enabled for the specified payment type. Possible values are Instant, Deferred, Disbursement, Recurring, Verification, and Retrieval.</summary>
    public string? PaymentType { get; set; }

    /// <summary>Returns payment providers from that offset.</summary>
    public string? StartIndex { get; set; }

    /// <summary>Returns the maximum number of payment providers specified by this field.</summary>
    public string? Count { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("countries", Countries)
            .Add("paymentType", PaymentType)
            .Add("startIndex", StartIndex)
            .Add("count", Count)
            .Values;
}
