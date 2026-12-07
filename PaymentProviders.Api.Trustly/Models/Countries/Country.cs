using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class Country
{
    /// <summary>Number Country numeric code defined in ISO 3166-1</summary>
    [JsonProperty("numericCode")]
    public long? NumericCode { get; set; }

    /// <summary>Country alpha2 code defined in ISO 3166-1</summary>
    [JsonProperty("alpha2Code")]
    public string? Alpha2Code { get; set; }

    /// <summary>Country alpha3 code defined in ISO 3166-1</summary>
    [JsonProperty("alpha3Code")]
    public string? Alpha3Code { get; set; }

    /// <summary>Country name</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Array of currencies supported by country</summary>
    [JsonProperty("currencies")]
    public List<string>? Currencies { get; set; }

    /// <summary>Array of payment types supported by country</summary>
    /// <seealso cref="PaymentType"/>
    [JsonProperty("paymentTypes")]
    public List<string>? PaymentTypes { get; set; }

    /// <summary>Array of Payment Provider Subtypes values supported by country</summary>
    /// <seealso cref="PaymentProviderSubtype"/>
    [JsonProperty("paymentProviderSubtypes")]
    public List<string>? PaymentProviderSubtypes { get; set; }

    /// <summary>Indicates if the country is currently supported</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }
}
