using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class PaymentMerchant
{
    /// <summary>Unique Trustly Merchant ID.</summary>
    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    /// <summary>Merchants name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
