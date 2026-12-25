using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class UserVerificationDetail
{
    [JsonProperty("detail")]
    public UserVerificationDetailDetail? Detail { get; set; }
}
