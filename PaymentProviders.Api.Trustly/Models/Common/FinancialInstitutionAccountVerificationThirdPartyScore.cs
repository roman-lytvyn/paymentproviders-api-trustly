namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Verification Third-Party Score: * <c>0</c>: Failed RT validation. (Verified Mapping = 0) * <c>100</c>: The supplier has a strong indication that this account is invalid. (Verified Mapping = 1) * <c>200</c>: The supplier has active non-bankable debt(s) on this account that are less than 3 years old. (Verified Mapping = 2) * <c>300</c>: The supplier has administrative returns on this account. (Verified Mapping = 3) * <c>400</c>: The supplier does not have Neg data on this account, but the format appears to be suspicious. (Verified Mapping = 4) * <c>500</c>: The supplier does not have data on this account or format. (Verified Mapping = 5) * <c>600</c>: The supplier has not seen this account, but the format appears valid. (Verified Mapping = 6) * <c>700</c>: The supplier has seen this account, but did not receive a final disposition on the transaction. (Verified Mapping = 7) * <c>800</c>: The supplier has seen this account, but not in the last 6 months. (Verified Mapping = 8) * <c>900</c>: The supplier has seen this account in the last 6 months. (Verified Mapping = 9) * <c>999</c>: The supplier has the highest confidence that this account is valid. (Verified Mapping = 10)</summary>
public static class FinancialInstitutionAccountVerificationThirdPartyScore
{
    public const string _0 = "0";

    public const string _100 = "100";

    public const string _200 = "200";

    public const string _300 = "300";

    public const string _400 = "400";

    public const string _500 = "500";

    public const string _600 = "600";

    public const string _700 = "700";

    public const string _800 = "800";

    public const string _900 = "900";

    public const string _999 = "999";
}
