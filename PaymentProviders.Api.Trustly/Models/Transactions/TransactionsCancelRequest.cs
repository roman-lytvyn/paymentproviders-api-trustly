using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsCancelRequest
{
    /// <summary>A specific merchant reference for this cancellation. For example, this could be a merchant order number or the same merchant reference value used in the original establish call.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>An optional message describing the reason for the cancellation. (maximum of 40 characters)</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>A specific reason code for this cancellation.</summary>
    [JsonProperty("reason")]
    public decimal? Reason { get; set; }

    /// <summary>A specific signature for this cancellation.</summary>
    [JsonProperty("signature")]
    public string? Signature { get; set; }
}
