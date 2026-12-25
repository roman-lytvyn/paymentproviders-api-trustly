using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary><c>establishData</c> is required to establish a new user authorization or to launch the Trustly UI for any other reason</summary>
public class EstablishData
{
    /// <summary>Your Merchant ID.</summary>
    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    /// <summary>The Payment Type of the transaction to create. Currently only Disbursement, Deferred, and Instant are supported.</summary>
    [JsonProperty("paymentType")]
    public decimal? PaymentType { get; set; }

    /// <summary>Return URL to use when the transaction is completed.</summary>
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <summary>Cancel URL to use if the user cancels the transaction.</summary>
    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    /// <summary>Notification URL to use for notifications associated with this transaction. This overrides the notification URL configured at the merchant level.</summary>
    [JsonProperty("notificationUrl")]
    public string? NotificationUrl { get; set; }

    [JsonProperty("data")]
    public string? Data { get; set; }

    /// <summary>Your client application access id. It will be provided to you.</summary>
    [JsonProperty("accessId")]
    public string? AccessId { get; set; }

    /// <summary>Request Signature that can be validated to verify the response authenticity.</summary>
    [JsonProperty("requestSignature")]
    public string? RequestSignature { get; set; }

    /// <summary>Transaction ID retrieved from Trustly.</summary>
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    /// <summary>An external reference from the merchant. Ex: Order identifier from merchant e-commerce application.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>Merchant order description</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>3-letter ISO Currency Code. Currently only USD is supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Specifies the KYC (Know Your Customer) type as number. The possible value is 1 (OnlineBanking). This field is optional and can only be used by merchants configured for Trustly ID.</summary>
    [JsonProperty("kycType")]
    public string? KycType { get; set; }

    /// <summary>The amount of the transaction. This represents the maximum amount of the transactions that can be processed with the Authorization. If the amount is 0.00, there will be no upper bound on the transaction. (10 characters with support for 2 decimal places)</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("verification")]
    public Verification? Verification { get; set; }

    /// <summary>The Trustly customer object, containing identification details and contact information.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("account")]
    public Account? Account { get; set; }

    [JsonProperty("metadata")]
    public TrustlyAttribute? Metadata { get; set; }

    [JsonProperty("trustlyABRequest")]
    public TrustlyABRequest? TrustlyABRequest { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}
