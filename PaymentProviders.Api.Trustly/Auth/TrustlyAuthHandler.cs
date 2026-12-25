using System.Net.Http.Headers;
using System.Text;

namespace PaymentProviders.Api.Trustly.Auth;

/// <summary>Adds the HTTP Basic <c>Authorization</c> header: the access id as the user name and the access key as the password.</summary>
internal sealed class TrustlyAuthHandler : DelegatingHandler
{
	private readonly AuthenticationHeaderValue _authorization;

	public TrustlyAuthHandler(TrustlyApiSettings settings, HttpMessageHandler inner) : base(inner)
	{
		var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.AccessId + ":" + settings.AccessKey));
		_authorization = new AuthenticationHeaderValue("Basic", credentials);
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		request.Headers.Authorization = _authorization;
		if (!request.Headers.UserAgent.Any())
			request.Headers.TryAddWithoutValidation("User-Agent", "PaymentProviders.Api.Trustly");

		return base.SendAsync(request, cancellationToken);
	}
}
