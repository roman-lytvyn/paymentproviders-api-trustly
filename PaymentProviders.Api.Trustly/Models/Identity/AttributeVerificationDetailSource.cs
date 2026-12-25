using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AttributeVerificationDetailSource
{
    /// <summary>The name of the entity where the attribute value was fetched from.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Indicates the type of the entity that provided this piece of data. It can be: * <c>1</c> the data came from a financial institution. * <c>2</c> the data came from the user. * <c>4</c> the data came from an external provider. * <c>5</c> the data came from the merchant.</summary>
    [JsonProperty("type")]
    public long? Type { get; set; }
}
