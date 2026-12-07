using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountsPostAccountFeedbackResponse200
{
    /// <summary>Successful message.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
