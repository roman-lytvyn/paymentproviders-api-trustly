using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Financial Institution account</summary>
public class AccountsPostAccountsTokenizeVerifyAccountResponse200
{
    /// <summary>Account owner name.</summary>
    [JsonProperty("nameOnAccount")]
    public string? NameOnAccount { get; set; }

    /// <summary>Account name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Financial Institution Account Type: * <c>-1</c>: Unknown * <c>0</c>: Other * <c>1</c>: Checking * <c>2</c>: Savings</summary>
    /// <seealso cref="AccountsTokenizePostResponsesContentApplicationJsonSchemaType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Financial Institution Account Profile: * <c>-1</c>: Unknown * <c>0</c>: Other * <c>1</c>: Personal * <c>2</c>: Business</summary>
    /// <seealso cref="AccountsTokenizePostResponsesContentApplicationJsonSchemaProfile"/>
    [JsonProperty("profile")]
    public string? Profile { get; set; }

    [JsonProperty("verification")]
    public FinancialInstitutionAccountVerification? Verification { get; set; }

    /// <summary>Financial institution account number</summary>
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank Routing Number provided by the selected account.</summary>
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    /// <summary>IBAN (International Bank Account Number) is an internationally agreed system of identifying bank accounts across national borders</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Account token for the returned account. This can be used to identify duplicate bank accounts in your system.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    [JsonProperty("providerId")]
    public string? ProviderId { get; set; }

    /// <summary>Details of the Financial institution</summary>
    [JsonProperty("paymentProvider")]
    public PaymentProvider? PaymentProvider { get; set; }

    /// <summary>If true, the account is verified.</summary>
    [JsonProperty("verified")]
    public bool? Verified { get; set; }

    /// <summary>2-character ISO code of the country for the bank account that was selected. Currently only the US, CA, UK, DE, and AU are supported.</summary>
    /// <seealso cref="AccountsTokenizePostResponsesContentApplicationJsonSchemaCountry"/>
    [JsonProperty("country")]
    public string? Country { get; set; }
}
