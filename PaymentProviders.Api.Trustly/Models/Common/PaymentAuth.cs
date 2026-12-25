using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class PaymentAuth
{
    /// <summary>Authorization token.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>See Authorization Status Values.</summary>
    [JsonProperty("status")]
    public long? Status { get; set; }

    /// <summary>Authorization message.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
