using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Transactions.EstablishAsync</c>.</summary>
public class TransactionsEstablishOptions
{
    /// <summary>If true, Trustly will return a transactionId that can be used with other API's. Either createTransaction or notify is required.</summary>
    public bool? CreateTransaction { get; set; }

    /// <summary>If true, Trustly will notify the User via SMS or Email with a URL that can be used to complete the transaction. Either createTransaction or notify is required.</summary>
    public bool? Notify { get; set; }

    /// <summary>Comma separated list of notification channels. Currently only sms and email are supported. Example: sms,email will send a notification via SMS and email to the User. Required if notify is true.</summary>
    public string? Channel { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .Add("createTransaction", CreateTransaction)
            .Add("notify", Notify)
            .Add("channel", Channel)
            .Values;
}
