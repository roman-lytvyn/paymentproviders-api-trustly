namespace PaymentProviders.Api.Trustly.IntegrationTests;

/// <summary>Endpoints no test can call successfully against the sandbox, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Needs an authorized transaction: the payer signs in to a bank in the Trustly lightbox, which no API call can do.",
			"POST /transactions/{transactionId}/capture", "POST /transactions/{transactionId}/capture/preAuth", "POST /transactions/{transactionId}/deposit",
			"POST /transactions/{transactionId}/reclaim", "POST /transactions/{transactionId}/refresh", "POST /transactions/{transactionId}/refund",
			"POST /transactions/{transactionId}/feedback");

		Add(reasons, "Reads data of a bank account the payer connected in the lightbox, which no API call can do.",
			"GET /transactions/{transactionId}/accountSummary", "GET /transactions/{transactionId}/payment/paymentProvider/account/balance",
			"GET /transactions/{transactionId}/payment/paymentProvider/user", "GET /transactions/{transactionId}/payment/paymentProvider/accounts",
			"GET /transactions/{transactionId}/payment/customer/verify",
			"GET /transactions/{transactionId}/user", "GET /transactions/{transactionId}/user/detail");

		Add(reasons, "Needs a bank account token or a recovery case, which the sandbox does not create without a connected bank account.",
			"POST /accounts/tokenize", "POST /accounts/verify", "POST /feedback", "POST /collections/recovery/dispute");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
