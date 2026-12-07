namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Verification Type: * <c>1</c>: Manual - The account was verified with manual account verification. For example, Manual Electronic Check and Micro Challenge Deposit. * <c>2</c>: Online Banking verification - The Account was verified using the Trustly Online Banking application. * <c>3</c>: Database verification - The Account was verified using the Trustly database or a Third-Party Service.</summary>
public static class FinancialInstitutionAccountVerificationType
{
    public const string _1 = "1";

    public const string _2 = "2";

    public const string _3 = "3";
}
