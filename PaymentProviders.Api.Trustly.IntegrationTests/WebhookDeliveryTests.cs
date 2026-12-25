using PaymentProviders.Api.Trustly.Webhooks;

namespace PaymentProviders.Api.Trustly.IntegrationTests;

/// <summary>
/// Real notifications Trustly sends for what the tests do. Each test establishes a transaction whose notification
/// address is a channel of the webhook inbox, see <see cref="WebhookInbox"/>, waits for the delivery and checks its
/// signature with the access key. Skipped when no inbox is configured.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(2);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectAsync("trustly");
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task CancelledTransaction_SendsCancel()
	{
		var established = await EstablishAsync(_inbox.Url);
		Ok(await Api.Transactions.CancelAsync(established.TransactionId!, new TransactionsCancelRequest { MerchantReference = established.MerchantReference }));

		var delivery = await _inbox.WaitForAsync(candidate => Find(candidate.Text, TrustlyWebhookEventTypes.Cancel, established.TransactionId!),
			Delivery, $"Cancel of {established.TransactionId}");

		var verifier = new TrustlyWebhookVerifier(TrustlyTestConfig.AccessKey!);
		Assert.That(verifier.Verify(delivery.Text, delivery.Header("Authorization")), Is.True, "The signature of the delivery does not match.");
	}

	private static bool Find(string body, string type, string transactionId)
	{
		if (string.IsNullOrWhiteSpace(body))
			return false;
		var notification = TrustlyNotificationReader.Parse(body);
		return notification.EventType == type && notification.ObjectId == transactionId;
	}
}
