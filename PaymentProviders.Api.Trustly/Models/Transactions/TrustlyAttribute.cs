using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TrustlyAttribute
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }
}
