using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsPostTransactionsRefreshResponse200
{
    [JsonProperty("refresh")]
    public TransactionsTransactionIdRefreshPostResponsesContentApplicationJsonSchemaRefresh? Refresh { get; set; }
}
