using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Payment Provider Transaction</summary>
public class PaymentProviderTransaction
{
    /// <summary>Unique payment provider transaction identifier.</summary>
    [JsonProperty("paymentProviderTransactionId")]
    public string? PaymentProviderTransactionId { get; set; }

    /// <summary>See Payment Provider Transaction Status Codes.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Payment provider transaction status message.</summary>
    [JsonProperty("statusMessage")]
    public string? StatusMessage { get; set; }

    [JsonProperty("signature")]
    public string? Signature { get; set; }

    [JsonProperty("statusDescription")]
    public string? StatusDescription { get; set; }

    [JsonProperty("paymentProcessor")]
    public PaymentProviderTransactionPaymentProcessor? PaymentProcessor { get; set; }

    [JsonProperty("thirdPartyDeclineCode")]
    public string? ThirdPartyDeclineCode { get; set; }

    [JsonProperty("clearingHouse")]
    public string? ClearingHouse { get; set; }

    /// <summary>Whether instant settlement was used for transaction.</summary>
    [JsonProperty("instantSettle")]
    public bool? InstantSettle { get; set; }
}
