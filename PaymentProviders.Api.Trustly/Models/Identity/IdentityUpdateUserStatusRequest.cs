using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class IdentityUpdateUserStatusRequest
{
    [JsonProperty("status")]
    public long? Status { get; set; }

    [JsonProperty("subStatus")]
    public long? SubStatus { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
