using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class CustomerLookupResponseErrorsListItems
{
    [JsonProperty("code")]
    public long? Code { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("domain")]
    public string? Domain { get; set; }

    [JsonProperty("occurredAt")]
    public long? OccurredAt { get; set; }
}
