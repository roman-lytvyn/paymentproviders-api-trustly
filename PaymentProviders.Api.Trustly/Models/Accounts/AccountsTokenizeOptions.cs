using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Accounts.TokenizeAsync</c>.</summary>
public class AccountsTokenizeOptions
{
    /// <summary>If true, Trustly will verify the provided account data. Default value is false.</summary>
    public bool? VerifyAccount { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("verifyAccount", VerifyAccount)
            .Values;
}
