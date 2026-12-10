using System.Text.Json;

namespace PaymentProviders.Api.Trustly.IntegrationTests;

/// <summary>
/// Settings of the Trustly sandbox application the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>TRUSTLY_KEY_FILE</c> and holds the members named in brackets:
/// <list type="bullet">
/// <item><c>TRUSTLY_ACCESS_ID</c> [<c>accessId</c>] - the access id of the sandbox application.</item>
/// <item><c>TRUSTLY_ACCESS_KEY</c> [<c>accessKey</c>] - the access key of the sandbox application.</item>
/// <item><c>TRUSTLY_MERCHANT_ID</c> [<c>merchantId</c>] - the merchant id of the sandbox account.</item>
/// </list>
/// </summary>
public static class TrustlyTestConfig
{
	public static string? AccessId => Read("TRUSTLY_ACCESS_ID", "accessId");

	public static string? AccessKey => Read("TRUSTLY_ACCESS_KEY", "accessKey");

	public static string? MerchantId => Read("TRUSTLY_MERCHANT_ID", "merchantId");

	public static bool IsComplete => AccessId != null && AccessKey != null && MerchantId != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("TRUSTLY_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
