namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Verification Status: * <c>1</c>: Automatic - Payment verification followed Trustly internal rules. * <c>2</c>: ToVerify - Payment transaction is held (status = OnHold) for further investigation and approval by the merchant. * <c>3</c>: Verified - Payment was verified and approved by the merchant or Trustly (see Verification Mode). * <c>4</c>: Refused - Payment was denied by the merchant or Trustly after verification.</summary>
public static class VerificationStatus
{
    public const string _1 = "1";

    public const string _2 = "2";

    public const string _3 = "3";

    public const string _4 = "4";
}
