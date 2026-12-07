using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>An object describing why an user verification has succeeded or failed.</summary>
public class UserVerificationReason
{
    /// <summary>An error code indicating why the user verification has failed. May be: * <c>-1</c>: no error. the verification was successful. * <c>1</c>: there was an internal, unspecified error (should not happen). * <c>2</c>: the user is below the minimum age. * <c>3</c>: some of the attributes did not meet the minimum verification criteria. * <c>4</c>: some mandatory attributes are not available. * <c>5</c>: the user was identified as a person who is deceased. * <c>6</c>: entries were matched during the screening process</summary>
    /// <seealso cref="UserVerificationErrorCode"/>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Descriptive text, in English, on why the user verification failed.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
