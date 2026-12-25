namespace PaymentProviders.Api.Trustly.Webhooks;

/// <summary>The fields of a notification Trustly posts to the <c>notificationUrl</c>.</summary>
public class TrustlyNotification
{
	public string? EventId { get; set; }

	/// <summary>One of <see cref="TrustlyWebhookEventTypes"/>.</summary>
	public string? EventType { get; set; }

	/// <summary>The id of the object the event is about, for a transaction its transaction id.</summary>
	public string? ObjectId { get; set; }

	public string? ObjectType { get; set; }

	public string? MerchantId { get; set; }

	public string? MerchantReference { get; set; }

	public string? Status { get; set; }

	public string? StatusMessage { get; set; }

	public string? CreatedAt { get; set; }

	/// <summary>Every field of the body, by its form name.</summary>
	public IReadOnlyDictionary<string, string> Fields { get; set; } = new Dictionary<string, string>();
}
