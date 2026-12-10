using System.Text;
using PaymentProviders.Api.Trustly.Signing;
using PaymentProviders.Api.Trustly.Webhooks;

namespace PaymentProviders.Api.Trustly.UnitTests;

public class WebhookTests
{
	// The example of the Trustly documentation.
	private const string Key = "vMBWAvMXdPM27F9qZEkr";

	private const string Body = "merchantId=1002463580&merchantReference=cb180040-7210-4ab9-97b7-415824754802&paymentType=2&transactionType=3&eventId=1002593570&eventType=Authorize&objectId=1002593555&objectType=Transaction&message=&timeZone=Etc%2FUTC&createdAt=1556234040954&accessId=M8RaHgEjBE54zuFYMRQq&paymentProviderTransaction.status=AC100&paymentProviderTransaction.statusMessage=AC100&status=2&statusMessage=Authorized";

	private const string Header = "Basic TThSYUhnRWpCRTU0enVGWU1SUXE6RVlOM0dYYXNyVlUxdlExdXlZejIyTk5RZHk0PQ==";

	[Test]
	public void AcceptsTheDocumentedExample()
	{
		Assert.That(new TrustlyWebhookVerifier(Key).Verify(Body, Header), Is.True);
		Assert.That(new TrustlyWebhookVerifier(Key).Verify(Body, Header.Substring(6)), Is.True);
	}

	[Test]
	public void RejectsATamperedBodyAndAWrongKey()
	{
		Assert.That(new TrustlyWebhookVerifier(Key).Verify(Body.Replace("status=2", "status=3"), Header), Is.False);
		Assert.That(new TrustlyWebhookVerifier("other").Verify(Body, Header), Is.False);
	}

	[Test]
	public void RejectsMissingAndMalformedHeaders()
	{
		var verifier = new TrustlyWebhookVerifier(Key);

		Assert.That(verifier.Verify(null, Header), Is.False);
		Assert.That(verifier.Verify(Body, null), Is.False);
		Assert.That(verifier.Verify(Body, "Basic !!!"), Is.False);
		Assert.That(verifier.Verify(Body, "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("no-colon"))), Is.False);
		Assert.Throws<ArgumentException>(() => new TrustlyWebhookVerifier(" "));
	}

	[Test]
	public void SignsTheFieldsInTheFixedOrderAndSkipsTheAbsentOnes()
	{
		var fields = new Dictionary<string, string?>
		{
			["amount"] = "1.00", ["accessId"] = "a", ["merchantId"] = "m", ["customer.name"] = "n", ["currency"] = "USD", ["unknown"] = "x", ["description"] = null
		};

		Assert.That(TrustlySignature.Canonical(fields), Is.EqualTo("accessId=a&merchantId=m&currency=USD&amount=1.00&customer.name=n"));
	}

	[Test]
	public void PrefixesAnAlternativeAlgorithm()
	{
		var fields = new Dictionary<string, string?> { ["accessId"] = "a" };

		Assert.That(TrustlySignature.ForRequest(Key, fields, TrustlyHashAlgorithm.HmacSha512), Does.StartWith("HmacSHA512:"));
		Assert.That(TrustlySignature.ForRequest(Key, fields), Does.Not.Contain(":"));
	}

	[Test]
	public void ReadsTheFieldsOfANotification()
	{
		var notification = TrustlyNotificationReader.Parse(Body);

		Assert.That(notification.EventType, Is.EqualTo(TrustlyWebhookEventTypes.Authorize));
		Assert.That(notification.ObjectId, Is.EqualTo("1002593555"));
		Assert.That(notification.ObjectType, Is.EqualTo("Transaction"));
		Assert.That(notification.Status, Is.EqualTo("2"));
		Assert.That(notification.Fields["timeZone"], Is.EqualTo("Etc/UTC"));
		Assert.Throws<ArgumentException>(() => TrustlyNotificationReader.Parse(" "));
	}
}
