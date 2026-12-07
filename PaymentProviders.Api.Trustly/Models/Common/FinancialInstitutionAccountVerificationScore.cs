namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Verification Score: * <c>0</c>: Invalid input. The account or routing number are invalid. (Verified Mapping = false) * <c>1</c>: There is a strong indication that the account is invalid. (Verified Mapping = false) * <c>2</c>: There are active non-bankable returns on this account that are less than 3 years old. (Verified Mapping = false) * <c>3</c>: There are administrative returns on this account. (Verified Mapping = false) * <c>4</c>: The format appears to be suspicious. (Verified Mapping = false) * <c>5</c>: There is no data on this account or format. (Verified Mapping = false) * <c>6</c>: We have not seen this account, but the format appears to be valid. (Verified Mapping = true) * <c>7</c>: We have seen this account but have not received a final disposition on the transaction. (Verified Mapping = true) * <c>8</c>: We have seen this account, but not in the last 6 months, and have seen no returns associated with the account. (Verified Mapping = true) * <c>9</c>: We have seen this account in the last 6 months and have seen no returns associated with the account. (Verified Mapping = true) * <c>10</c>: This account has been directly validated with/by the financial institution or 3rd party. We have the highest confidence that this account is valid. (Verified Mapping = true)</summary>
public static class FinancialInstitutionAccountVerificationScore
{
    public const string _0 = "0";

    public const string _1 = "1";

    public const string _2 = "2";

    public const string _3 = "3";

    public const string _4 = "4";

    public const string _5 = "5";

    public const string _6 = "6";

    public const string _7 = "7";

    public const string _8 = "8";

    public const string _9 = "9";

    public const string _10 = "10";
}
