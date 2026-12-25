namespace PaymentProviders.Api.Trustly.Models;

/// <summary>The result of the comparison: * <c>-1</c>: Inconclusive * <c>0</c>: NoMatch * <c>1</c>: PartialMatch * <c>2</c>: Match</summary>
public static class VerifyCustomerMatchResult
{
    public const string _1 = "-1";

    public const string _0 = "0";

    public const string _1Value = "1";

    public const string _2 = "2";
}
