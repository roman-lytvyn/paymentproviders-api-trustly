using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Attribute details as part of a Trustly ID user verification details</summary>
public class AttributeVerificationDetail
{
    /// <summary>Which attribute does this entry refer to.</summary>
    /// <seealso cref="AttributeVerificationDetailName"/>
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("source")]
    public AttributeVerificationDetailSource? Source { get; set; }

    /// <summary>Unix Timestamp in milliseconds (since the epoch) when the attribute was fetched from an external source and associated with the user.</summary>
    [JsonProperty("createdAt")]
    public long? CreatedAt { get; set; }

    /// <summary>Link to user attribute using JSON pointer syntax.</summary>
    [JsonProperty("link")]
    public string? Link { get; set; }

    [JsonProperty("verification")]
    public List<AttributeVerification>? Verification { get; set; }
}
