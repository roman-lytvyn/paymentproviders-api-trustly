using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>The segmented version of a given name.</summary>
public class SegmentedName
{
    /// <summary>The title of a given full name.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The first name of a given full name.</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>The list of middle names of a given full name.</summary>
    [JsonProperty("middleName")]
    public List<string>? MiddleName { get; set; }

    /// <summary>The last name of a given full name.</summary>
    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    /// <summary>The suffix of a given full name.</summary>
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }
}
