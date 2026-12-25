using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Details of the Financial institution</summary>
public class PaymentProvider
{
    /// <summary>A unique identifier for the Payment Provider.</summary>
    [JsonProperty("paymentProviderId")]
    public string? PaymentProviderId { get; set; }

    [JsonProperty("type")]
    public decimal? Type { get; set; }

    /// <summary>Payment Provider name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Whether payment provider supports instant payout.</summary>
    [JsonProperty("instantPayoutAvailable")]
    public bool? InstantPayoutAvailable { get; set; }

    /// <summary>Financial Institution Account Type: * <c>1000</c>: Online Banking * <c>2000</c>: Manual Entry * <c>2001</c>: Manual Entry with Challenge Deposit</summary>
    /// <seealso cref="PaymentProviderAccountType"/>
    [JsonProperty("subType")]
    public string? SubType { get; set; }

    [JsonProperty("swift")]
    public string? Swift { get; set; }

    /// <summary>Valid mailing or billing address associated with the customer</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>2-character ISO code of the country for the bank account that was selected. Currently only the US, CA, UK, DE, and AU are supported.</summary>
    /// <seealso cref="PaymentProviderCountry"/>
    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("instantPayment")]
    public bool? InstantPayment { get; set; }
}
