using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class Verification
{
    /// <summary>Verification Status: * <c>1</c>: Automatic - Payment verification followed Trustly internal rules. * <c>2</c>: ToVerify - Payment transaction is held (status = OnHold) for further investigation and approval by the merchant. * <c>3</c>: Verified - Payment was verified and approved by the merchant or Trustly (see Verification Mode). * <c>4</c>: Refused - Payment was denied by the merchant or Trustly after verification.</summary>
    /// <seealso cref="VerificationStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Verification Mode: * <c>1</c>: VerifiedByMerchant * <c>2</c>: ApprovedByMerchant * <c>3</c>: VerifiedByTrustly * <c>4</c>: AmountAuthorizedByMerchant</summary>
    /// <seealso cref="VerificationMode"/>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>If true, the Customer information (name and zip code) was verified against information provided by the User's bank.</summary>
    [JsonProperty("verifyCustomer")]
    public bool? VerifyCustomer { get; set; }
}
