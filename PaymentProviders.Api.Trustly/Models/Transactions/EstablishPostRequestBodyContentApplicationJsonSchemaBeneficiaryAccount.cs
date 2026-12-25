using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Financial institution account associated with the ultimate beneficiary of a transaction. Required when using <c>paymentType: Instant</c> for Money Transfer</summary>
public class EstablishPostRequestBodyContentApplicationJsonSchemaBeneficiaryAccount
{
    [JsonProperty("accountNumber")]
    public decimal? AccountNumber { get; set; }

    /// <summary>International Bank Account Number (IBAN)</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Details of the Financial institution</summary>
    [JsonProperty("paymentProvider")]
    public PaymentProvider? PaymentProvider { get; set; }
}
