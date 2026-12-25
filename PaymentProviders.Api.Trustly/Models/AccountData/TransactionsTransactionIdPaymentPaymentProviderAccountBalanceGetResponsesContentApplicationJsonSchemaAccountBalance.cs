using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsTransactionIdPaymentPaymentProviderAccountBalanceGetResponsesContentApplicationJsonSchemaAccountBalance
{
    [JsonProperty("account")]
    public TransactionsTransactionIdPaymentPaymentProviderAccountBalanceGetResponsesContentApplicationJsonSchemaAccountBalanceAccount? Account { get; set; }

    /// <summary>Funds currently available for withdrawal or spending (after pending transactions). Returns a decimal numeric string.</summary>
    [JsonProperty("available")]
    public string? Available { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
