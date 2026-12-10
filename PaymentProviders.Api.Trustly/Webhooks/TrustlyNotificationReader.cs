namespace PaymentProviders.Api.Trustly.Webhooks;

/// <summary>Reads the form-encoded body of a notification.</summary>
public static class TrustlyNotificationReader
{
	/// <summary>Reads a body that was verified with <see cref="TrustlyWebhookVerifier"/>.</summary>
	/// <exception cref="ArgumentException">The body is empty.</exception>
	public static TrustlyNotification Parse(string body)
	{
		if (string.IsNullOrWhiteSpace(body))
			throw new ArgumentException("A notification body is required.", nameof(body));

		var fields = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var pair in body.Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries))
		{
			var equals = pair.IndexOf('=');
			var name = Decode(equals < 0 ? pair : pair.Substring(0, equals));
			fields[name] = equals < 0 ? "" : Decode(pair.Substring(equals + 1));
		}

		return new TrustlyNotification
		{
			EventId = Get(fields, "eventId"),
			EventType = Get(fields, "eventType"),
			ObjectId = Get(fields, "objectId"),
			ObjectType = Get(fields, "objectType"),
			MerchantId = Get(fields, "merchantId"),
			MerchantReference = Get(fields, "merchantReference"),
			Status = Get(fields, "status"),
			StatusMessage = Get(fields, "statusMessage"),
			CreatedAt = Get(fields, "createdAt"),
			Fields = fields
		};
	}

	private static string? Get(Dictionary<string, string> fields, string name) =>
		fields.TryGetValue(name, out var value) ? value : null;

	private static string Decode(string text) => Uri.UnescapeDataString(text.Replace('+', ' '));
}
