using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsTransactionIdRefreshPostResponsesContentApplicationJsonSchemaRefresh
{
    [JsonProperty("processId")]
    public string? ProcessId { get; set; }
}
