using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class VerifyCustomerMatch
{
    /// <summary>The customer attribute that was compared. For example, customer.name or customer.address.zip.</summary>
    [JsonProperty("attribute")]
    public string? Attribute { get; set; }

    /// <summary>The result of the comparison: * <c>-1</c>: Inconclusive * <c>0</c>: NoMatch * <c>1</c>: PartialMatch * <c>2</c>: Match</summary>
    /// <seealso cref="VerifyCustomerMatchResult"/>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <summary>The data source used for comparison: * <c>1</c>: Profile * <c>2</c>: SelectedAccount * <c>3</c>: OtherAccounts * <c>4</c>: TrustlyUser</summary>
    /// <seealso cref="VerifyCustomerMatchSource"/>
    [JsonProperty("source")]
    public string? Source { get; set; }
}
