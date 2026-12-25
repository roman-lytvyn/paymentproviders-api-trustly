namespace PaymentProviders.Api.Trustly.UnitTests;

public static class TestClient
{
	public static TrustlyApiClient Client(this StubHandler stub) =>
		new(new TrustlyApiSettings { AccessId = "id-1", AccessKey = "key-1" }, innerHandler: stub);

	public static string Header(this HttpRequestMessage request, string name) =>
		request.Headers.TryGetValues(name, out var values) ? string.Join(",", values) : "";

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		// base64 of "id-1:key-1"
		Assert.That(request.Headers.Authorization?.Scheme, Is.EqualTo("Basic"));
		Assert.That(request.Headers.Authorization?.Parameter, Is.EqualTo("aWQtMTprZXktMQ=="));
	}
}
