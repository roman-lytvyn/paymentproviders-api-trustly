namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Specifies the type of transaction to create. Possible values are Instant, Deferred, Disbursement, Recurring, Verification, and Retrieval. Default is Retrieval. Note: If your application is configured for "Money Transfer" and utilizes the "Instant" <c>paymentType</c> several properties under <c>customer</c>, <c>beneficiary</c> and <c>beneficiaryAccount</c> will be required. &gt; See Send money for more details.</summary>
public static class EstablishPostRequestBodyContentApplicationJsonSchemaPaymentType
{
    public const string Retrieval = "Retrieval";

    public const string Deferred = "Deferred";

    public const string Disbursement = "Disbursement";

    public const string Instant = "Instant";

    public const string Recurring = "Recurring";

    public const string Verification = "Verification";
}
