using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsTransactionIdPaymentPaymentProviderAccountBalanceGetResponsesContentApplicationJsonSchemaAccountBalanceAccount
{
    /// <summary>Payment provider ID.</summary>
    [JsonProperty("providerId")]
    public string? ProviderId { get; set; }

    [JsonProperty("paymentProvider")]
    public PaymentProvider? PaymentProvider { get; set; }

    /// <summary>Account owner name.</summary>
    [JsonProperty("nameOnAccount")]
    public string? NameOnAccount { get; set; }

    /// <summary>2-character ISO code of the country for the bank account that was selected. Currently only the US, CA, UK, DE, and AU are supported.</summary>
    /// <seealso cref="TransactionsTransactionIdPaymentPaymentProviderAccountBalanceGetResponsesContentApplicationJsonSchemaAccountBalanceAccountCountry"/>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>A description to identify an specific account (e.g. "Test checking account")</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>See Financial Institution Account Type Values.</summary>
    [JsonProperty("type")]
    public decimal? Type { get; set; }

    /// <summary>See Financial Institution Account Profile Values</summary>
    [JsonProperty("profile")]
    public decimal? Profile { get; set; }

    /// <summary>Bank Account Number or VAN if <c>virtualAccountRoutingPair</c> is equal to <c>true</c>.</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>IBAN (International Bank Account Number) is an internationally agreed system of identifying bank accounts across national borders</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Indicates if the account is verified or not.</summary>
    [JsonProperty("verified")]
    public bool? Verified { get; set; }

    [JsonProperty("verification")]
    public FinancialInstitutionAccountVerification? Verification { get; set; }

    [JsonProperty("source")]
    public decimal? Source { get; set; }

    /// <summary>Bank Routing Number.</summary>
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>The Account Token.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>The last 4 digits of the real account number.</summary>
    [JsonProperty("accountNumberLastFour")]
    public string? AccountNumberLastFour { get; set; }

    /// <summary>Indicates if account is using virtual/tokenized account and routing numbers (VANs/TANs) or not.</summary>
    [JsonProperty("virtualAccountRoutingPair")]
    public bool? VirtualAccountRoutingPair { get; set; }

    /// <summary>(Only Brazilian Accounts) Personal or business taxpayer identifier.</summary>
    [JsonProperty("taxId")]
    public string? TaxId { get; set; }
}
