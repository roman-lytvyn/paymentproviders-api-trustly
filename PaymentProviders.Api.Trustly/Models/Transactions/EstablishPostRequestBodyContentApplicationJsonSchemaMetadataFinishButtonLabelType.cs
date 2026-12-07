namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Modify the final button label of the Trustly UI. The default label is "Continue", by passing a supported alternative in this property the button label can be changed to "Pay Now", "Deposit" or "Withdraw".</summary>
public static class EstablishPostRequestBodyContentApplicationJsonSchemaMetadataFinishButtonLabelType
{
    public const string Pay = "pay";

    public const string Deposit = "deposit";

    public const string Withdraw = "withdraw";
}
