using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Details on the user verification.</summary>
public class UserVerificationResult
{
    /// <summary>A code indicating the final outcome of the verification. May be: * <c>1</c>: the verification was rejected. * <c>2</c>: the verification was inconclusive. * <c>3</c>: the verification was approved.</summary>
    /// <seealso cref="UserVerificationResultCode"/>
    [JsonProperty("result")]
    public string? Result { get; set; }

    [JsonProperty("reasons")]
    public List<UserVerificationReason>? Reasons { get; set; }

    [JsonProperty("screeningResult")]
    public List<List<ScreeningResultItems>>? ScreeningResult { get; set; }
}
