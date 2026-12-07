using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

public class AttributeVerification
{
    /// <summary>The name of the entity that verified the attribute.</summary>
    [JsonProperty("trustedEntity")]
    public string? TrustedEntity { get; set; }

    /// <summary>Indicates the type of the entity that verified this piece of data. It can be: * <c>1</c> verified by a financial institution. * <c>2</c> verified by user input. * <c>3</c> verified by the Trustly internal database. * <c>4</c> verified by an external provider.</summary>
    [JsonProperty("verificationType")]
    public long? VerificationType { get; set; }

    /// <summary>Indicates which type of verification was performed. It can be: * <c>1</c> means electronic identity verification. * <c>2</c> meaning it is manual document verification. * <c>3</c> meaning it is OCR verification. * <c>4</c> meaning it is Trusted Entity.</summary>
    [JsonProperty("verificationMethod")]
    public long? VerificationMethod { get; set; }

    /// <summary>Indicates the result of the individual attribute verification. It can be: * <c>1</c> meaning the attribute did not match the expected value. * <c>2</c> meaning the result was inconclusive. * <c>3</c> meaning attribute did match the expected attribute.</summary>
    [JsonProperty("result")]
    public long? Result { get; set; }

    /// <summary>Unix Timestamp in milliseconds (since the epoch) when the verification took place.</summary>
    [JsonProperty("verifiedAt")]
    public long? VerifiedAt { get; set; }
}
