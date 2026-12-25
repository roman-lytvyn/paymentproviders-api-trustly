namespace PaymentProviders.Api.Trustly.Models;

/// <summary>An error code indicating why the user verification has failed. May be: * <c>-1</c>: no error. the verification was successful. * <c>1</c>: there was an internal, unspecified error (should not happen). * <c>2</c>: the user is below the minimum age. * <c>3</c>: some of the attributes did not meet the minimum verification criteria. * <c>4</c>: some mandatory attributes are not available. * <c>5</c>: the user was identified as a person who is deceased. * <c>6</c>: entries were matched during the screening process</summary>
public static class UserVerificationErrorCode
{
    public const string _1 = "-1";

    public const string _1Value = "1";

    public const string _2 = "2";

    public const string _3 = "3";

    public const string _4 = "4";

    public const string _5 = "5";

    public const string _6 = "6";
}
