using System.Collections.Concurrent;

namespace PaymentProviders.Api.Trustly.IntegrationTests;

/// <summary>Remembers every request the tests send and the status Trustly answered with.</summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Method, string Path, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = await base.SendAsync(request, cancellationToken);
		Calls.Enqueue((request.Method.Method, request.RequestUri!.AbsolutePath.Replace("/api/v1", ""), (int)response.StatusCode));
		return response;
	}
}
