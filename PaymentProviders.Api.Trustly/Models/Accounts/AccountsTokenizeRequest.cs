using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountsTokenizeRequest
{
    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    [JsonProperty("account")]
    public AccountsTokenizePostRequestBodyContentApplicationJsonSchemaAccount? Account { get; set; }
}
