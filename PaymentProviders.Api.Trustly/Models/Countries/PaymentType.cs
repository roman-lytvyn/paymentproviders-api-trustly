namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Payment Type: * <c>instant</c>: Instant payment. The debit instruction is automatically initiated with that day''s batch after consumer authorization. * <c>deferred</c>: Deferred payment. Payment is authorized but the capture operation must be called to initiate the debit. You can start to initiate multiple captures that are less than or equal to the original transaction authorization amount. * <c>recurring</c>: Recurring payment. Same as deferred but associated to a payment agreement between consumer and merchant that defines how much and when the capture can be started. * <c>disbursement</c>: Disbursement payment. This payment type can only be used for disbursements. * <c>verification</c>: This payment type is used to verify the customer financial institution account as the payments will be done outside of the Trustly system. * <c>retrieval</c>: Data retrieval. This payment type is used to retrieve account and user information from Trustly without an associated payment request. This payment type is not enabled by default. Contact Trustly if you need this feature.</summary>
public static class PaymentType
{
    public const string Instant = "instant";

    public const string Deferred = "deferred";

    public const string Recurring = "recurring";

    public const string Disbursement = "disbursement";

    public const string Verification = "verification";

    public const string Retrieval = "retrieval";
}
