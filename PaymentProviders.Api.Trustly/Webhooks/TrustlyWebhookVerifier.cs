using System.Text;
using PaymentProviders.Api.Trustly.Signing;

namespace PaymentProviders.Api.Trustly.Webhooks;

/// <summary>
/// Checks that a notification comes from Trustly. The body is form-encoded; its URL-decoded text is signed with the access key,
/// and the signature arrives in the <c>Authorization</c> header as <c>Basic base64(accessId:signature)</c>.
/// </summary>
public class TrustlyWebhookVerifier
{
	private readonly string _accessKey;

	/// <param name="accessKey">The access key of the application.</param>
	public TrustlyWebhookVerifier(string accessKey)
	{
		if (string.IsNullOrWhiteSpace(accessKey))
			throw new ArgumentException("An access key is required.", nameof(accessKey));

		_accessKey = accessKey;
	}

	/// <summary>Checks a notification.</summary>
	/// <param name="body">The raw body, exactly as it was received.</param>
	/// <param name="authorizationHeader">The value of the <c>Authorization</c> header, with or without the <c>Basic </c> prefix.</param>
	public bool Verify(string? body, string? authorizationHeader)
	{
		if (body == null || string.IsNullOrWhiteSpace(authorizationHeader))
			return false;

		try
		{
			var encoded = authorizationHeader!.Trim();
			if (encoded.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
				encoded = encoded.Substring(6).Trim();

			var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
			var colon = decoded.IndexOf(':');
			if (colon < 0)
				return false;

			var received = decoded.Substring(colon + 1);
			// The signed text is the decoded body; '+' stands for a space.
			var text = Uri.UnescapeDataString(body.Replace('+', ' '));
			var expected = TrustlySignature.Sign(_accessKey, text);
			return FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.UTF8.GetBytes(received));
		}
		catch (Exception ex) when (ex is FormatException or ArgumentException or UriFormatException)
		{
			return false;
		}
	}

	private static bool FixedTimeEquals(byte[] left, byte[] right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
