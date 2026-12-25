using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsRefreshRequest
{
    /// <summary>Token received from the Authorize event. Note: string value must be URL encoded.</summary>
    [JsonProperty("splitToken")]
    public string? SplitToken { get; set; }
}
