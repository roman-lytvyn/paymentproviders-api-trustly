using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class PaymentProvidersGetPaymentProvidersResponse200
{
    [JsonProperty("paymentProviders")]
    public List<PaymentProvider>? PaymentProviders { get; set; }

    [JsonProperty("startIndex")]
    public decimal? StartIndex { get; set; }

    [JsonProperty("itemsPerPage")]
    public decimal? ItemsPerPage { get; set; }
}
