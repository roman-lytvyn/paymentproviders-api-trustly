using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class UserVerificationDetailDetail
{
    [JsonProperty("verification")]
    public List<UserVerificationResult>? Verification { get; set; }

    [JsonProperty("attribute")]
    public List<AttributeVerificationDetail>? Attribute { get; set; }
}
