using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AccountDataListSelectedAccountsResponse200
{
    [JsonProperty("accounts")]
    public List<Account>? Accounts { get; set; }
}
