using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class CustomersPostCustomersCustomerIdResponse200
{
    /// <summary>The Trustly customer object, containing identification details and contact information.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }
}
