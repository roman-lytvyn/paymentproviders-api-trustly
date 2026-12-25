using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class CustomerLookupResponse
{
    /// <summary>True if a transaction has ever been made with any of the provided identifiers.</summary>
    [JsonProperty("isInTrustlyNetwork")]
    public bool? IsInTrustlyNetwork { get; set; }

    /// <summary>Present only on error responses.</summary>
    [JsonProperty("errorsList")]
    public List<CustomerLookupResponseErrorsListItems>? ErrorsList { get; set; }
}
