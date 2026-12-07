using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Provide additional use case-specific properties in this object.</summary>
public class EstablishPostRequestBodyContentApplicationJsonSchemaMetadata
{
    /// <summary>Display language for text in the Trustly UI using the ISO 639 Language Code format (e.g. <c>de_DE</c> or <c>fr_CA</c>). Defaults to <c>en_US</c> if not provided.</summary>
    [JsonProperty("lang")]
    public string? Lang { get; set; }

    /// <summary>Modify the final button label of the Trustly UI. The default label is "Continue", by passing a supported alternative in this property the button label can be changed to "Pay Now", "Deposit" or "Withdraw".</summary>
    /// <seealso cref="EstablishPostRequestBodyContentApplicationJsonSchemaMetadataFinishButtonLabelType"/>
    [JsonProperty("finishButtonLabelType")]
    public string? FinishButtonLabelType { get; set; }

    /// <summary>Configuration required for mobile app compatibility with OAuth bank login flows. More details can be found in the OAuth and Mobile apps guide.</summary>
    /// <seealso cref="EstablishPostRequestBodyContentApplicationJsonSchemaMetadataIntegrationContext"/>
    [JsonProperty("integrationContext")]
    public string? IntegrationContext { get; set; }

    /// <summary>The deep link url associated with your mobile application. When users are directed to an external bank login or bank application on success or failure they will be redirected to this url. More details can be found in the OAuth and Mobile apps guide.</summary>
    [JsonProperty("urlScheme")]
    public string? UrlScheme { get; set; }

    /// <summary>Properties relating to Trustly In-Person configuration. Required for Trustly In-Person apps.</summary>
    [JsonProperty("clc")]
    public EstablishPostRequestBodyContentApplicationJsonSchemaMetadataClc? Clc { get; set; }
}
