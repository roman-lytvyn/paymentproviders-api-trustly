namespace PaymentProviders.Api.Trustly.Models;

/// <summary>A code indicating the final outcome of the verification. May be: * <c>1</c>: the verification was rejected. * <c>2</c>: the verification was inconclusive. * <c>3</c>: the verification was approved.</summary>
public static class UserVerificationResultCode
{
    public const string _1 = "1";

    public const string _2 = "2";

    public const string _3 = "3";
}
