using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsCaptureRequest
{
    /// <summary>A specific merchant reference for this capture such as an order number. If your account is configured for idempotency, this value must be unique to prevent duplicate transactions.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>The amount to be captured. If the value is omitted, the maximum allowed amount is captured. (maximum of 10 characters with support for 2 decimal places)</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Encrypted token received from the Authorize event. Note, token may include url escape characters which must be encoded or the request will result in an error.</summary>
    [JsonProperty("splitToken")]
    public string? SplitToken { get; set; }

    /// <summary>International Bank Account Number (IBAN)</summary>
    [JsonProperty("beneficiaryAccount.iban")]
    public string? BeneficiaryAccountIban { get; set; }

    /// <summary>Account Number</summary>
    [JsonProperty("beneficiaryAccount.accountNumber")]
    public string? BeneficiaryAccountAccountNumber { get; set; }

    /// <summary>Name of financial institution. 35 characters maximum.</summary>
    [JsonProperty("beneficiaryAccount.paymentProvider.name")]
    public string? BeneficiaryAccountPaymentProviderName { get; set; }

    /// <summary>International SWIFT code of the payment provider</summary>
    [JsonProperty("beneficiaryAccount.paymentProvider.swift")]
    public string? BeneficiaryAccountPaymentProviderSwift { get; set; }

    /// <summary>Routing Number (9 digits)"</summary>
    [JsonProperty("beneficiaryAccount.paymentProvider.routingNumber")]
    public string? BeneficiaryAccountPaymentProviderRoutingNumber { get; set; }

    /// <summary>2-letter ISO country code of the beneficiary financial institution</summary>
    [JsonProperty("beneficiaryAccount.paymentProvider.country")]
    public string? BeneficiaryAccountPaymentProviderCountry { get; set; }

    /// <summary>Customer full legal name</summary>
    [JsonProperty("beneficiary.name")]
    public string? BeneficiaryName { get; set; }

    /// <summary>Customer email address</summary>
    [JsonProperty("beneficiary.email")]
    public string? BeneficiaryEmail { get; set; }

    /// <summary>Customer date of birth</summary>
    [JsonProperty("beneficiary.dateOfBirth")]
    public string? BeneficiaryDateOfBirth { get; set; }

    /// <summary>Customer tax ID (e.g. SSN [US], SIN [CA])</summary>
    [JsonProperty("beneficiary.taxId")]
    public string? BeneficiaryTaxId { get; set; }

    /// <summary>Street address of the beneficiary financial institution</summary>
    [JsonProperty("beneficiary.address.address1")]
    public string? BeneficiaryAddressAddress1 { get; set; }

    /// <summary>Street address line 2 of the beneficiary financial institution (if applicable)</summary>
    [JsonProperty("beneficiary.address.address2")]
    public string? BeneficiaryAddressAddress2 { get; set; }

    /// <summary>City or Locality of the beneficiary financial institution</summary>
    [JsonProperty("beneficiary.address.city")]
    public string? BeneficiaryAddressCity { get; set; }

    /// <summary>State or Province of the beneficiary financial institution</summary>
    [JsonProperty("beneficiary.address.state")]
    public string? BeneficiaryAddressState { get; set; }

    /// <summary>ZIP or postal code of the beneficiary financial institution</summary>
    [JsonProperty("beneficiary.address.zip")]
    public string? BeneficiaryAddressZip { get; set; }

    /// <summary>2 character ISO Country code of the beneficiary financial institution</summary>
    [JsonProperty("beneficiary.address.country")]
    public string? BeneficiaryAddressCountry { get; set; }

    /// <summary>The method by which the recipient will receive the funds.</summary>
    /// <seealso cref="TransactionsTransactionIdCapturePostRequestBodyContentApplicationXWwwFormUrlencodedSchemaMetadataRemittanceWithdrawalMethod"/>
    [JsonProperty("metadata.remittance.withdrawalMethod")]
    public string? MetadataRemittanceWithdrawalMethod { get; set; }

    /// <summary>Optional interaction ID parameter for Preauthorization and Capture APIs, inclusion of which signifies consumer interaction tied to data obtained from getTrustlyInteraction function. If not specified, Trustly assumes the consumer is present in session. Set to "consumerNotPresent" to signify that the transaction is merchant-initiated and the consumer is not present.</summary>
    [JsonProperty("interactionId")]
    public string? InteractionId { get; set; }
}
