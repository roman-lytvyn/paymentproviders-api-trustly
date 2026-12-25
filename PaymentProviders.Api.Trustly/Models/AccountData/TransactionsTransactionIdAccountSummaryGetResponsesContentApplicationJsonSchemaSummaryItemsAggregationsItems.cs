using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class TransactionsTransactionIdAccountSummaryGetResponsesContentApplicationJsonSchemaSummaryItemsAggregationsItems
{
    [JsonProperty("days")]
    public long? Days { get; set; }

    [JsonProperty("activityEarliestDate")]
    public long? ActivityEarliestDate { get; set; }

    [JsonProperty("activityLatestDate")]
    public long? ActivityLatestDate { get; set; }

    [JsonProperty("balanceMax")]
    public string? BalanceMax { get; set; }

    [JsonProperty("balanceMin")]
    public string? BalanceMin { get; set; }

    [JsonProperty("balanceAvg")]
    public string? BalanceAvg { get; set; }

    [JsonProperty("depositCount")]
    public long? DepositCount { get; set; }

    [JsonProperty("depositAmountTotal")]
    public string? DepositAmountTotal { get; set; }

    [JsonProperty("depositAmountMax")]
    public string? DepositAmountMax { get; set; }

    [JsonProperty("withdrawalCount")]
    public long? WithdrawalCount { get; set; }

    [JsonProperty("withdrawalAmountTotal")]
    public string? WithdrawalAmountTotal { get; set; }

    [JsonProperty("withdrawalAmountMax")]
    public string? WithdrawalAmountMax { get; set; }

    [JsonProperty("overdraftCount")]
    public long? OverdraftCount { get; set; }

    [JsonProperty("overdraftAmountTotal")]
    public string? OverdraftAmountTotal { get; set; }

    [JsonProperty("nsfCount")]
    public long? NsfCount { get; set; }

    [JsonProperty("nsfFeeAmountTotal")]
    public string? NsfFeeAmountTotal { get; set; }
}
