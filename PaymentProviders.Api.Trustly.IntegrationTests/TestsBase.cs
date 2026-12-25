using PaymentProviders.Api.Trustly.Signing;

namespace PaymentProviders.Api.Trustly.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Trustly sandbox, so nothing is charged. They are skipped
/// (not failed) when no credentials are configured, see <see cref="TrustlyTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static TrustlyApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static TrustlyApiClient Api
	{
		get
		{
			if (!TrustlyTestConfig.IsComplete)
				Assert.Ignore("Set TRUSTLY_ACCESS_ID, TRUSTLY_ACCESS_KEY and TRUSTLY_MERCHANT_ID (or TRUSTLY_KEY_FILE) to run the integration tests.");

			return _client ??= new TrustlyApiClient(new TrustlyApiSettings
			{
				AccessId = TrustlyTestConfig.AccessId!,
				AccessKey = TrustlyTestConfig.AccessKey!,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Trustly accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(TrustlyResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Trustly refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(TrustlyResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(TrustlyResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>Establishes a deferred 10.00 USD transaction, which stays open until it is cancelled.</summary>
	protected static async Task<EstablishData> EstablishAsync(string? notificationUrl = null)
	{
		var accessId = TrustlyTestConfig.AccessId!;
		var merchantId = TrustlyTestConfig.MerchantId!;
		var reference = Unique("order");
		var description = "Test order";
		var returnUrl = "https://example.com/return";
		var cancelUrl = "https://example.com/cancel";
		notificationUrl ??= "https://example.com/trustly/notifications";

		var fields = new Dictionary<string, string?>
		{
			["accessId"] = accessId,
			["merchantId"] = merchantId,
			["description"] = description,
			["currency"] = "USD",
			["amount"] = "10.00",
			["merchantReference"] = reference,
			["paymentType"] = "Deferred"
		};

		return Ok(await Api.Transactions.EstablishAsync(new TransactionsEstablishRequest
		{
			AccessId = accessId,
			MerchantId = merchantId,
			Description = description,
			Currency = "USD",
			Amount = "10.00",
			MerchantReference = reference,
			PaymentType = "Deferred",
			ReturnUrl = returnUrl,
			CancelUrl = cancelUrl,
			NotificationUrl = notificationUrl,
			RequestSignature = TrustlySignature.ForRequest(TrustlyTestConfig.AccessKey!, fields)
		}));
	}
}
