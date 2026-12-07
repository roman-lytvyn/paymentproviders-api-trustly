using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class ScreeningResultItems
{
    /// <summary>Type of screening being performed. May be: * <c>1</c>: Watchlist Screening. * <c>2</c>: Adverse Media Screening. * <c>3</c>: PEP Screening.</summary>
    /// <seealso cref="ScreeningResultScreeningType"/>
    [JsonProperty("screeningType")]
    public string? ScreeningType { get; set; }

    /// <summary>Match score indicating the strength of a match.</summary>
    [JsonProperty("score")]
    public string? Score { get; set; }

    /// <summary>Name of the user.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>List of known aliases.</summary>
    [JsonProperty("aliases")]
    public List<string>? Aliases { get; set; }

    /// <summary>Date of birth.</summary>
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Nationality.</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>Source of the information.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Region of the source.</summary>
    [JsonProperty("sourceRegion")]
    public string? SourceRegion { get; set; }

    /// <summary>Additional remarks.</summary>
    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    /// <summary>Caution notes.</summary>
    [JsonProperty("caution")]
    public string? Caution { get; set; }

    /// <summary>Source's URL.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Full street address of the user with city and country.</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>Gender of the user.</summary>
    /// <seealso cref="WatchlistScreeningResultGender"/>
    [JsonProperty("gender")]
    public string? Gender { get; set; }

    /// <summary>Designation date.</summary>
    [JsonProperty("designationDate")]
    public string? DesignationDate { get; set; }

    /// <summary>The name of the entity that provided the watchlist match.</summary>
    [JsonProperty("trustedEntity")]
    public string? TrustedEntity { get; set; }

    /// <summary>Text description.</summary>
    [JsonProperty("text")]
    public string? Text { get; set; }

    /// <summary>The adverse media title.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The adverse media date.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>Country.</summary>
    [JsonProperty("contry")]
    public string? Contry { get; set; }

    [JsonProperty("professionalHistory")]
    public List<string>? ProfessionalHistory { get; set; }
}
