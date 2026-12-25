namespace PaymentProviders.Api.Trustly.Webhooks;

/// <summary>The values of the <c>eventType</c> field of a Trustly notification.</summary>
public static class TrustlyWebhookEventTypes
{
	public const string Establish = "Establish";
	public const string Authorize = "Authorize";
	public const string DataReady = "DataReady";
	public const string Update = "Update";
	public const string Process = "Process";
	public const string Complete = "Complete";
	public const string Cancel = "Cancel";
	public const string Cancelled = "Cancelled";
	public const string Expire = "Expire";
	public const string Failed = "Failed";
	public const string Deny = "Deny";
	public const string Dispute = "Dispute";
	public const string Reconcile = "Reconcile";
	public const string Refund = "Refund";
	public const string Reverse = "Reverse";
	public const string Refresh = "Refresh";
	public const string ConsentRevoked = "CONSENT_REVOKED";
}
