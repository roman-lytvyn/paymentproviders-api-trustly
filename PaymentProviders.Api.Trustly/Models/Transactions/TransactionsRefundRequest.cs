using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsRefundRequest
{
    /// <summary>A specific merchant reference for this refund. For example, this could be a merchant order number or the same merchant reference value used in the original establish call.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>The amount to be refunded which can be less or equal than the current balance of the transaction being refunded. If the value is omitted the remaining balance is refunded. (maximum of 10 characters with support for 2 decimal places)</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
