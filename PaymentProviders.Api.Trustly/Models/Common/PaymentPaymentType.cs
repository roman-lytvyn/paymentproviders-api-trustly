namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Financial Institution Account Type: * <c>1</c>: Instant - Instant payment. The debit instruction is automatically initiated with that day's batch after consumer authorization. * <c>2</c>: Deferred - Deferred payment. Payment is authorized but the capture operation must be called to initiate the debit. You can start to initiate multiple captures that are less than or equal to the original transaction authorization amount. * <c>3</c>: Recurring - Recurring payment. Same as deferred but associated to a payment agreement between consumer and merchant that defines how much and when the capture can be started. * <c>4</c>: Disbursement - Disbursement payment. This payment type can only be used for disbursements. * <c>5</c>: Verification - This payment type is used to verify the customer financial institution account as the payments will be done outside of the Trustly system. * <c>6</c>: Retrieval Data retrieval. This payment type is used to retrieve account and user information from Trustly without an associated payment request. This payment type is not enabled by default. Contact Trustly if you need this feature.</summary>
public static class PaymentPaymentType
{
    public const string _1 = "1";

    public const string _2 = "2";

    public const string _3 = "3";

    public const string _4 = "4";

    public const string _5 = "5";

    public const string _6 = "6";
}
