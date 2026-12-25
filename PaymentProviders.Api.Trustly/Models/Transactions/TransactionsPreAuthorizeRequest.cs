using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsPreAuthorizeRequest
{
    /// <summary>A specific merchant reference for this preauthorization. For example, this could be a merchant order number or the same merchant reference value used in the original establish call.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>Number of hours the preauthorization will be valid for.</summary>
    [JsonProperty("period")]
    public long? Period { get; set; }

    /// <summary>The amount to be authorized. (maximum of 10 characters with support for 2 decimal places). Required if the bank authorization was created with an amount of 0.00. If not specified, then the full amount of the bank authorization will be used.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Token received on the Authorize event.</summary>
    [JsonProperty("splitToken")]
    public string? SplitToken { get; set; }

    /// <summary>The merchant's tier associated with the customer (e.g. vip).</summary>
    [JsonProperty("externalTier")]
    public string? ExternalTier { get; set; }

    /// <summary>The method by which the recipient will receive the funds.</summary>
    /// <seealso cref="TransactionsTransactionIdCapturePreAuthPostRequestBodyContentApplicationXWwwFormUrlencodedSchemaMetadataRemittanceWithdrawalMethod"/>
    [JsonProperty("metadata.remittance.withdrawalMethod")]
    public string? MetadataRemittanceWithdrawalMethod { get; set; }

    /// <summary>Optional interaction ID parameter for Preauthorization and Capture APIs, inclusion of which signifies consumer interaction tied to data obtained from getTrustlyInteraction function. If not specified, Trustly assumes the consumer is present in session. Set to "consumerNotPresent" to signify that the transaction is merchant-initiated and the consumer is not present.</summary>
    [JsonProperty("interactionId")]
    public string? InteractionId { get; set; }
}
