using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TrustlyABRequest
{
    [JsonProperty("successURL")]
    public string? SuccessURL { get; set; }

    [JsonProperty("failURL")]
    public string? FailURL { get; set; }

    [JsonProperty("uRLTarget")]
    public string? URLTarget { get; set; }

    [JsonProperty("callbackURL")]
    public string? CallbackURL { get; set; }

    [JsonProperty("notificationURL")]
    public string? NotificationURL { get; set; }
}
