using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountsPostFeedbackRequest
{
    /// <summary>A unique Trustly merchant identifier.</summary>
    [JsonProperty("merchantId")]
    public decimal? MerchantId { get; set; }

    /// <summary>The token is required only when account number and routing number are not sent and vice-versa.</summary>
    [JsonProperty("account")]
    public FeedbackPostRequestBodyContentApplicationJsonSchemaAccount? Account { get; set; }

    /// <summary>The resulting feedback of an ACH transaction</summary>
    [JsonProperty("feedback")]
    public Feedback? Feedback { get; set; }
}
