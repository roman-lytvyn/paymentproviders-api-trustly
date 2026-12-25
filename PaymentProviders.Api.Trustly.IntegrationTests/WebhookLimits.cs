using System.Reflection;
using PaymentProviders.Api.Trustly.Webhooks;

namespace PaymentProviders.Api.Trustly.IntegrationTests;

/// <summary>
/// The event types of <see cref="TrustlyWebhookEventTypes"/> no test can have delivered, each with the reason.
/// Cancelling an established transaction is an API call and is delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The event types the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[] { TrustlyWebhookEventTypes.Cancel };

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var type in LibraryTypes().Except(Delivered))
			reasons[type] = Reason(type);
		return reasons;
	}

	private static string Reason(string type) =>
		type == TrustlyWebhookEventTypes.Refund || type == TrustlyWebhookEventTypes.Reverse || type == TrustlyWebhookEventTypes.Dispute || type == TrustlyWebhookEventTypes.Reconcile
			? "Follows a captured payment, which needs a payer to authorize it in the Trustly lightbox."
			: "Follows a payer or a bank in the Trustly lightbox, which no API call can complete.";

	/// <summary>Every event type constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryTypes() =>
		typeof(TrustlyWebhookEventTypes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
