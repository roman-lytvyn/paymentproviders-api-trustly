using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Countries.ListAsync</c>.</summary>
public class CountriesListOptions
{
    /// <summary>2-character ISO code of the country for the bank account that was selected. Currently only the US, CA, UK, DE, and AU are supported.</summary>
    /// <seealso cref="CountriesGetParametersCountry"/>
    public string? Country { get; set; }

    /// <summary>Returns the countries that support this Payment Type.</summary>
    public string? PaymentType { get; set; }

    /// <summary>Returns the countries that support this Payment Provider SubType</summary>
    public string? PaymentProviderSubType { get; set; }

    /// <summary>If true, returns all countries that are currently supported. Default value is true.</summary>
    public string? Enabled { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("country", Country)
            .Add("paymentType", PaymentType)
            .Add("paymentProvider.subType", PaymentProviderSubType)
            .Add("enabled", Enabled)
            .Values;
}
