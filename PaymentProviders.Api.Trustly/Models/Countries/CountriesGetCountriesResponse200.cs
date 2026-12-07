using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class CountriesGetCountriesResponse200
{
    [JsonProperty("countries")]
    public List<Country>? Countries { get; set; }
}
