using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>The Trustly customer object, containing identification details and contact information.</summary>
public class Customer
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

    /// <summary>A unique Trustly customer identifier.</summary>
    [JsonProperty("customerId")]
    public string? CustomerId { get; set; }

    /// <summary>A unique merchant customer identifier.</summary>
    [JsonProperty("externalId")]
    public string? ExternalId { get; set; }

    /// <summary>A unique Trustly merchant identifier.</summary>
    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    /// <summary>Date of the user's first transaction in your system, regardless of payment method used as a UNIX timestamp.</summary>
    [JsonProperty("enrollDate")]
    public long? EnrollDate { get; set; }

    /// <summary>Range that determines how low-risk the customer represents to the merchant</summary>
    [JsonProperty("vip")]
    public string? Vip { get; set; }

    /// <summary>Customer currency.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Customer account balance (not associated with a financial institution account).</summary>
    [JsonProperty("balance")]
    public string? Balance { get; set; }

    /// <summary>Organization number for business accounts</summary>
    [JsonProperty("organizationNumber")]
    public string? OrganizationNumber { get; set; }

    /// <summary>It should describe the customer''s rank to the merchant (e.g. Gold, Diamond, 4 stars, etc.)</summary>
    [JsonProperty("externalTier")]
    public string? ExternalTier { get; set; }

    /// <summary>Unique customer identity throughout different banks.</summary>
    [JsonProperty("personId")]
    public string? PersonId { get; set; }

    /// <summary>Object for sending merchant-specific custom data.</summary>
    [JsonProperty("customData")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? CustomData { get; set; }

    [JsonProperty("driverLicense")]
    public DriverLicense? DriverLicense { get; set; }

    /// <summary>Customer National ID</summary>
    [JsonProperty("nationalId")]
    public string? NationalId { get; set; }
}
