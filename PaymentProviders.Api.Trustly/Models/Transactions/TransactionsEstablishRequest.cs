using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsEstablishRequest
{
    /// <summary>Your Trustly-provided Merchant ID.</summary>
    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    /// <summary>Your Trustly-provided client application access ID.</summary>
    [JsonProperty("accessId")]
    public string? AccessId { get; set; }

    /// <summary>The amount of the transaction. This represents the maximum amount of the transactions that can be processed with the Authorization. If the amount is 0.00, there will be no upper bound on the transaction. (10 characters with support for 2 decimal places)</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>3-letter ISO Currency Code.</summary>
    /// <seealso cref="EstablishPostRequestBodyContentApplicationJsonSchemaCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A summary description of the order. Do not pass Consumer PII (name, email address, etc) in this field.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The URL where the user should be redirected to when the user successfully authorizes the transaction (must be a valid URL or function).</summary>
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the user should be redirected to if the user exits or the transaction is canceled (must be a valid URL or function).</summary>
    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    /// <summary>Notification URL to use for notifications associated with this transaction. This overrides the notification URL configured by Trustly during onboarding.</summary>
    [JsonProperty("notificationUrl")]
    public string? NotificationUrl { get; set; }

    /// <summary>Specifies the type of transaction to create. Possible values are Instant, Deferred, Disbursement, Recurring, Verification, and Retrieval. Default is Retrieval. Note: If your application is configured for "Money Transfer" and utilizes the "Instant" <c>paymentType</c> several properties under <c>customer</c>, <c>beneficiary</c> and <c>beneficiaryAccount</c> will be required. &gt; See Send money for more details.</summary>
    /// <seealso cref="EstablishPostRequestBodyContentApplicationJsonSchemaPaymentType"/>
    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    /// <summary>Request Signature used to secure the request.</summary>
    [JsonProperty("requestSignature")]
    public string? RequestSignature { get; set; }

    /// <summary>Optionally displays the provided transaction amount to the user throughout the Lightbox experience. Note: This value must be sent as a JSON string (for example, <c>"10.50"</c>), not as a numeric value.</summary>
    [JsonProperty("displayAmount")]
    public string? DisplayAmount { get; set; }

    /// <summary>A unique identifier that you create to represent the Transaction in the Trustly system.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>The Trustly customer object, containing identification details and contact information.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    /// <summary>Account information. Required if paymentType is Verification and a transactionId is not included.</summary>
    [JsonProperty("account")]
    public EstablishPostRequestBodyContentApplicationJsonSchemaAccount? Account { get; set; }

    /// <summary>The ultimate beneficiary of this payment. Required when using <c>paymentType: Instant</c> for Money Transfer</summary>
    [JsonProperty("beneficiary")]
    public EstablishPostRequestBodyContentApplicationJsonSchemaBeneficiary? Beneficiary { get; set; }

    /// <summary>Financial institution account associated with the ultimate beneficiary of a transaction. Required when using <c>paymentType: Instant</c> for Money Transfer</summary>
    [JsonProperty("beneficiaryAccount")]
    public EstablishPostRequestBodyContentApplicationJsonSchemaBeneficiaryAccount? BeneficiaryAccount { get; set; }

    /// <summary>Specifies the KYC (Know Your Customer) type. This field is optional and can only be used by merchants configured for Trustly ID.</summary>
    [JsonProperty("kycType")]
    public string? KycType { get; set; }

    /// <summary>Provide additional use case-specific properties in this object.</summary>
    [JsonProperty("metadata")]
    public EstablishPostRequestBodyContentApplicationJsonSchemaMetadata? Metadata { get; set; }
}
