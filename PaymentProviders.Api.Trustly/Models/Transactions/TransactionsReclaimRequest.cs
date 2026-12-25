using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsReclaimRequest
{
    /// <summary>A specific merchant reference for this reclaim. For example, this could be a merchant order number or the same merchant reference value used in the original establish call.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>The amount to be reclaimed which can be less or equal than the current balance of the deposit transaction being reclaimed. If the value is omitted the remaining balance is reclaimed. (maximum of 10 characters with support for 2 decimal places)</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
