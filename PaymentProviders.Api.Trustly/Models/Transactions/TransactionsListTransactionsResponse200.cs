using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsListTransactionsResponse200
{
    [JsonProperty("transactions")]
    public List<Transaction>? Transactions { get; set; }
}
