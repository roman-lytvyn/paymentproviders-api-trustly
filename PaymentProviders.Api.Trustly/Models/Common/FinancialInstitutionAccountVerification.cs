using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class FinancialInstitutionAccountVerification
{
    /// <summary>true if the account is verified; false otherwise.</summary>
    [JsonProperty("verified")]
    public bool? Verified { get; set; }

    /// <summary>Verification Type: * <c>1</c>: Manual - The account was verified with manual account verification. For example, Manual Electronic Check and Micro Challenge Deposit. * <c>2</c>: Online Banking verification - The Account was verified using the Trustly Online Banking application. * <c>3</c>: Database verification - The Account was verified using the Trustly database or a Third-Party Service.</summary>
    /// <seealso cref="FinancialInstitutionAccountVerificationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>If true, there is enough balance in account.</summary>
    [JsonProperty("hasEnoughFunds")]
    public bool? HasEnoughFunds { get; set; }

    /// <summary>The date and time the verification was completed as a UNIX timestamp.</summary>
    [JsonProperty("verificationDate")]
    public long? VerificationDate { get; set; }

    /// <summary>Verification Score: * <c>0</c>: Invalid input. The account or routing number are invalid. (Verified Mapping = false) * <c>1</c>: There is a strong indication that the account is invalid. (Verified Mapping = false) * <c>2</c>: There are active non-bankable returns on this account that are less than 3 years old. (Verified Mapping = false) * <c>3</c>: There are administrative returns on this account. (Verified Mapping = false) * <c>4</c>: The format appears to be suspicious. (Verified Mapping = false) * <c>5</c>: There is no data on this account or format. (Verified Mapping = false) * <c>6</c>: We have not seen this account, but the format appears to be valid. (Verified Mapping = true) * <c>7</c>: We have seen this account but have not received a final disposition on the transaction. (Verified Mapping = true) * <c>8</c>: We have seen this account, but not in the last 6 months, and have seen no returns associated with the account. (Verified Mapping = true) * <c>9</c>: We have seen this account in the last 6 months and have seen no returns associated with the account. (Verified Mapping = true) * <c>10</c>: This account has been directly validated with/by the financial institution or 3rd party. We have the highest confidence that this account is valid. (Verified Mapping = true)</summary>
    /// <seealso cref="FinancialInstitutionAccountVerificationScore"/>
    [JsonProperty("score")]
    public string? Score { get; set; }

    /// <summary>Verification Third-Party Score: * <c>0</c>: Failed RT validation. (Verified Mapping = 0) * <c>100</c>: The supplier has a strong indication that this account is invalid. (Verified Mapping = 1) * <c>200</c>: The supplier has active non-bankable debt(s) on this account that are less than 3 years old. (Verified Mapping = 2) * <c>300</c>: The supplier has administrative returns on this account. (Verified Mapping = 3) * <c>400</c>: The supplier does not have Neg data on this account, but the format appears to be suspicious. (Verified Mapping = 4) * <c>500</c>: The supplier does not have data on this account or format. (Verified Mapping = 5) * <c>600</c>: The supplier has not seen this account, but the format appears valid. (Verified Mapping = 6) * <c>700</c>: The supplier has seen this account, but did not receive a final disposition on the transaction. (Verified Mapping = 7) * <c>800</c>: The supplier has seen this account, but not in the last 6 months. (Verified Mapping = 8) * <c>900</c>: The supplier has seen this account in the last 6 months. (Verified Mapping = 9) * <c>999</c>: The supplier has the highest confidence that this account is valid. (Verified Mapping = 10)</summary>
    /// <seealso cref="FinancialInstitutionAccountVerificationThirdPartyScore"/>
    [JsonProperty("thirdPartyScore")]
    public string? ThirdPartyScore { get; set; }

    /// <summary>Number of tries allowed.</summary>
    [JsonProperty("numberOfTries")]
    public decimal? NumberOfTries { get; set; }

    /// <summary>Number of remaining attempts.</summary>
    [JsonProperty("numberOfAttemptsLeft")]
    public decimal? NumberOfAttemptsLeft { get; set; }
}
