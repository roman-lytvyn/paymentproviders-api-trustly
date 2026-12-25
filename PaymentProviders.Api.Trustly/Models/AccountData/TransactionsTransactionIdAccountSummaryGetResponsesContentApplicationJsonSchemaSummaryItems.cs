using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsTransactionIdAccountSummaryGetResponsesContentApplicationJsonSchemaSummaryItems
{
    [JsonProperty("selectedAccount")]
    public bool? SelectedAccount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("nameOnAccount")]
    public string? NameOnAccount { get; set; }

    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    [JsonProperty("aggregations")]
    public List<TransactionsTransactionIdAccountSummaryGetResponsesContentApplicationJsonSchemaSummaryItemsAggregationsItems>? Aggregations { get; set; }
}
