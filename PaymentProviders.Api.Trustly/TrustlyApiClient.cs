using System.Net.Http.Headers;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Trustly.Auth;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly;

/// <summary>
/// Entry point of the Trustly API. Each area is a property with its operations; every call
/// returns a <see cref="TrustlyResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class TrustlyApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Access id, access key and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public TrustlyApiClient(TrustlyApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.AccessId))
			throw new ArgumentException("AccessId is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.AccessKey))
			throw new ArgumentException("AccessKey is required.", nameof(settings));

		HttpMessageHandler transportHandler = new TrustlyAuthHandler(settings, innerHandler ?? new HttpClientHandler());
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(settings.Address) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Trustly", typeof(TrustlyApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new TrustlyTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the sandbox or the production server.</summary>
	/// <param name="accessId">The access id of the application.</param>
	/// <param name="accessKey">The access key of the application.</param>
	/// <param name="environment">The server to call; the sandbox when omitted.</param>
	public static TrustlyApiClient Create(string accessId, string accessKey, TrustlyEnvironment environment = TrustlyEnvironment.Sandbox) =>
		new(new TrustlyApiSettings { AccessId = accessId, AccessKey = accessKey, Environment = environment });
}
