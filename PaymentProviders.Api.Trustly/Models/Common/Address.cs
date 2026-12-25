using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Valid mailing or billing address associated with the customer</summary>
public class Address
{
    /// <summary>Address Line 1.</summary>
    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    /// <summary>Address City.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>2 character ISO State code.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>5 character US Zip Code.</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }

    /// <summary>2 character ISO Country code. Currently only the US is supported.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Address Line 2.</summary>
    [JsonProperty("address2")]
    public string? Address2 { get; set; }
}
