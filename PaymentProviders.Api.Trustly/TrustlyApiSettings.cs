namespace PaymentProviders.Api.Trustly;

/// <summary>Connection settings of a <see cref="TrustlyApiClient"/>.</summary>
public class TrustlyApiSettings
{
	/// <summary>The access id of the application; it is the user name of the HTTP Basic sign-in.</summary>
	public string AccessId { get; set; } = null!;

	/// <summary>The access key of the application; it is the password of the HTTP Basic sign-in and the key of the request and notification signatures.</summary>
	public string AccessKey { get; set; } = null!;

	/// <summary>Whether to call the sandbox or the production server. The default is the sandbox.</summary>
	public TrustlyEnvironment Environment { get; set; } = TrustlyEnvironment.Sandbox;

	/// <summary>The address of the API; when set it replaces the address of the <see cref="Environment"/>.</summary>
	public string? ApiAddress { get; set; }

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }

	internal string Address => ApiAddress ?? (Environment == TrustlyEnvironment.Production ? "https://trustly.one/api/v1" : "https://sandbox.trustly.one/api/v1");
}

/// <summary>The Trustly server to call.</summary>
public enum TrustlyEnvironment
{
	/// <summary><c>https://sandbox.trustly.one/api/v1</c>, which uses test data.</summary>
	Sandbox,

	/// <summary><c>https://trustly.one/api/v1</c>, which uses live data.</summary>
	Production
}
