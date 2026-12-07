using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountsTokenizePostRequestBodyContentApplicationJsonSchemaAccount
{
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>IBAN (International Bank Account Number) is an internationally agreed system of identifying bank accounts across national borders</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>The name of the account owner for name verification purposes.</summary>
    [JsonProperty("nameOnAccount")]
    public string? NameOnAccount { get; set; }
}
