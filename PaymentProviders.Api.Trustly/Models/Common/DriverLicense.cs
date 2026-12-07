using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>A driver's license.</summary>
public class DriverLicense
{
    /// <summary>Driver License number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>2 character ISO State code.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}
