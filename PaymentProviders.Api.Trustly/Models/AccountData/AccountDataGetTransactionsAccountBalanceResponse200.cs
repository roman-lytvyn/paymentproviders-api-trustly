using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountDataGetTransactionsAccountBalanceResponse200
{
    [JsonProperty("accountBalance")]
    public TransactionsTransactionIdPaymentPaymentProviderAccountBalanceGetResponsesContentApplicationJsonSchemaAccountBalance? AccountBalance { get; set; }
}
