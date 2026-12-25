using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountsVerifyRequest
{
    /// <summary>A unique Trustly merchant identifier.</summary>
    [JsonProperty("merchantId")]
    public decimal? MerchantId { get; set; }

    [JsonProperty("account")]
    public AccountsVerifyPostRequestBodyContentApplicationJsonSchemaAccount? Account { get; set; }
}
