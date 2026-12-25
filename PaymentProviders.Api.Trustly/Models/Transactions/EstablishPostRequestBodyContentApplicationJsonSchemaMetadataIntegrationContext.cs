namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Configuration required for mobile app compatibility with OAuth bank login flows. More details can be found in the OAuth and Mobile apps guide.</summary>
public static class EstablishPostRequestBodyContentApplicationJsonSchemaMetadataIntegrationContext
{
    public const string InAppBrowser = "InAppBrowser";

    public const string InAppBrowserNotify = "InAppBrowserNotify";

    public const string ExternalBrowser = "ExternalBrowser";
}
