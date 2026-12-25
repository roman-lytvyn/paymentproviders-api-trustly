using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class PaymentProviderTransactionPaymentProcessor
{
    [JsonProperty("paymentProcessorId")]
    public string? PaymentProcessorId { get; set; }

    [JsonProperty("type")]
    public long? Type { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("shortName")]
    public string? ShortName { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("active")]
    public string? Active { get; set; }
}
