using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Trustly User</summary>
public class User
{
    /// <summary>The full name of the user</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Array of addresses associated with the user.</summary>
    [JsonProperty("address")]
    public List<Address>? Address { get; set; }

    /// <summary>Array of phone numbers associated with the user.</summary>
    [JsonProperty("phone")]
    public List<string>? Phone { get; set; }

    /// <summary>Array of e-mail addresses associated with the user.</summary>
    [JsonProperty("email")]
    public List<string>? Email { get; set; }

    /// <summary>The date of birth of the user in the format YYYY-MM-DD</summary>
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    /// <summary>The user's government issued tax ID e.g. SSN (US) or SIN (CA)</summary>
    [JsonProperty("taxId")]
    public string? TaxId { get; set; }

    /// <summary>If <c>true</c>, then the user is deceased.</summary>
    [JsonProperty("deceased")]
    public bool? Deceased { get; set; }

    /// <summary>A driver's license.</summary>
    [JsonProperty("driverLicense")]
    public DriverLicense? DriverLicense { get; set; }

    /// <summary>Indicates if the user has got a successful result in all verifications and is eligible.</summary>
    [JsonProperty("eligible")]
    public bool? Eligible { get; set; }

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
