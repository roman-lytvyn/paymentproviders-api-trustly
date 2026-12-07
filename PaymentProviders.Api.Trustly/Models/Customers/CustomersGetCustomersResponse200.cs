using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class CustomersGetCustomersResponse200
{
    [JsonProperty("customers")]
    public List<Customer>? Customers { get; set; }
}
