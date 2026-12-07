using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsDepositRequest
{
    /// <summary>A specific merchant reference for this deposit. For example, this could be a merchant order number or the same merchant reference value used in the original establish call.</summary>
    [JsonProperty("merchantReference")]
    public string? MerchantReference { get; set; }

    /// <summary>The amount to be sent. (maximum of 10 characters with support for 2 decimal places)</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Whether instant payout for the deposit will be attempted.</summary>
    [JsonProperty("instantPayoutRequest")]
    public bool? InstantPayoutRequest { get; set; }

    /// <summary>The merchant's tier associated with the customer (e.g. vip).</summary>
    [JsonProperty("externalTier")]
    public string? ExternalTier { get; set; }
}
