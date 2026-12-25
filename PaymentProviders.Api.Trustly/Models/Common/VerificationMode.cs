namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Verification Mode: * <c>1</c>: VerifiedByMerchant * <c>2</c>: ApprovedByMerchant * <c>3</c>: VerifiedByTrustly * <c>4</c>: AmountAuthorizedByMerchant</summary>
public static class VerificationMode
{
    public const string _1 = "1";

    public const string _2 = "2";

    public const string _3 = "3";

    public const string _4 = "4";
}
