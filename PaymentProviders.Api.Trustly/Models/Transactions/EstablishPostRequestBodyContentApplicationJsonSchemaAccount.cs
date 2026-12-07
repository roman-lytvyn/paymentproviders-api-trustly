using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Account information. Required if paymentType is Verification and a transactionId is not included.</summary>
public class EstablishPostRequestBodyContentApplicationJsonSchemaAccount
{
    /// <summary>Bank Routing Number</summary>
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>Bank Account Number</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>Financial Institution Account Type</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
