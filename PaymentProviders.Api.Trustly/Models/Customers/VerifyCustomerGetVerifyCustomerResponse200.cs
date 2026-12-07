using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class VerifyCustomerGetVerifyCustomerResponse200
{
    [JsonProperty("matches")]
    public List<VerifyCustomerMatch>? Matches { get; set; }
}
