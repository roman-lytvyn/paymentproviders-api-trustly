using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountDataGetTransactionAccountSummaryResponse200
{
    [JsonProperty("customerId")]
    public string? CustomerId { get; set; }

    [JsonProperty("lastUpdated")]
    public long? LastUpdated { get; set; }

    [JsonProperty("summary")]
    public List<TransactionsTransactionIdAccountSummaryGetResponsesContentApplicationJsonSchemaSummaryItems>? Summary { get; set; }
}
