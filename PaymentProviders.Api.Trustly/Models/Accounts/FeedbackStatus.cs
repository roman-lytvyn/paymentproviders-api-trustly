namespace PaymentProviders.Api.Trustly.Models;

/// <summary>The final status of the payment operation: * <c>2</c>: Authorized * <c>3</c>: Processed * <c>4</c>: Completed * <c>5</c>: Failed * <c>6</c>: Expired * <c>7</c>: Canceled * <c>9</c>: Disputed * <c>10</c>: Reversed * <c>13</c>: Voided</summary>
public static class FeedbackStatus
{
    public const string _2 = "2";

    public const string _3 = "3";

    public const string _4 = "4";

    public const string _5 = "5";

    public const string _6 = "6";

    public const string _7 = "7";

    public const string _9 = "9";

    public const string _10 = "10";

    public const string _13 = "13";
}
