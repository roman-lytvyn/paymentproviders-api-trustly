using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class DisputesCreateRequest
{
    /// <summary>Transaction ID retrieved from a Trustly Dispute Webhook.</summary>
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    /// <summary>The amount to be captured. If the value is omitted, the maximum allowed amount is captured. (maximum of 10 characters with support for 2 decimal places).</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
