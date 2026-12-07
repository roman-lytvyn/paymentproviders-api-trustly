using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Properties relating to Trustly In-Person configuration. Required for Trustly In-Person apps.</summary>
public class EstablishPostRequestBodyContentApplicationJsonSchemaMetadataClc
{
    /// <summary>ID number for property or location</summary>
    [JsonProperty("propertyId")]
    public decimal? PropertyId { get; set; }

    /// <summary>ID number specific to an associated Electronic Wagering System</summary>
    [JsonProperty("machineId")]
    public decimal? MachineId { get; set; }

    /// <summary>Timestamp of QR code generation</summary>
    [JsonProperty("qrTimestamp")]
    public string? QrTimestamp { get; set; }

    /// <summary>Player tracking number</summary>
    [JsonProperty("playerNumber")]
    public decimal? PlayerNumber { get; set; }
}
