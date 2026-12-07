using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Financial Institution User</summary>
public class FIUser
{
    /// <summary>Internal use only.</summary>
    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    [JsonProperty("paymentProvider")]
    public PaymentProvider? PaymentProvider { get; set; }

    /// <summary>Array of User Name's associated with the Bank Account.</summary>
    [JsonProperty("name")]
    public List<dynamic>? Name { get; set; }

    /// <summary>Array of Addresses associated with the Bank Account. See Address Object.</summary>
    [JsonProperty("address")]
    public List<Address>? Address { get; set; }

    /// <summary>Array of Phone Numbers associated with the Bank Account.</summary>
    [JsonProperty("phone")]
    public List<dynamic>? Phone { get; set; }

    /// <summary>Array of Email Addresses associated with the Bank Account.</summary>
    [JsonProperty("email")]
    public List<dynamic>? Email { get; set; }

    /// <summary>Timestamp representing the time the User Object was created.</summary>
    [JsonProperty("createdAt")]
    public long? CreatedAt { get; set; }

    /// <summary>Timestamp representing the time the User Object was last updated.</summary>
    [JsonProperty("updatedAt")]
    public long? UpdatedAt { get; set; }

    /// <summary>The segmented version of a given name.</summary>
    [JsonProperty("segmentedName")]
    public SegmentedName? SegmentedName { get; set; }
}
