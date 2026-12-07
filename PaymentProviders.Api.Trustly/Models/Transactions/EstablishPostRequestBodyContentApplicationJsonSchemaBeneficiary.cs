using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>The ultimate beneficiary of this payment. Required when using <c>paymentType: Instant</c> for Money Transfer</summary>
public class EstablishPostRequestBodyContentApplicationJsonSchemaBeneficiary
{
    /// <summary>Full name of the Customer</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Customer tax ID (e.g. SSN [US], SIN [CA]). *May be required depending on industry and location.*</summary>
    [JsonProperty("taxId")]
    public string? TaxId { get; set; }

    /// <summary>Valid mailing or billing address associated with the customer</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>Customer phone number.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Customer email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customer date of birth.</summary>
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    /// <summary>The record created date and time as a UNIX timestamp.</summary>
    [JsonProperty("createdAt")]
    public long? CreatedAt { get; set; }

    /// <summary>The record created date and time as a UNIX timestamp.</summary>
    [JsonProperty("updatedAt")]
    public long? UpdatedAt { get; set; }
}
