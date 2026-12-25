using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class PaymentsListPaymentsResponse200
{
    [JsonProperty("payments")]
    public List<Payment>? Payments { get; set; }

    [JsonProperty("startIndex")]
    public decimal? StartIndex { get; set; }

    [JsonProperty("itemsPerPage")]
    public decimal? ItemsPerPage { get; set; }
}
