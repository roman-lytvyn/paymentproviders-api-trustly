using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>The token is required only when account number and routing number are not sent and vice-versa.</summary>
public class FeedbackPostRequestBodyContentApplicationJsonSchemaAccount
{
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>The token received as return of the Tokenize API.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
