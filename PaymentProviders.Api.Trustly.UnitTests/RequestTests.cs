using System.Net;
using PaymentProviders.Api.Trustly.Models;

namespace PaymentProviders.Api.Trustly.UnitTests;

public class RequestTests
{
	[Test]
	public async Task UsesTheSandboxByDefaultAndTheProductionServerOnRequest()
	{
		var sandbox = new StubHandler();
		await sandbox.Client().Countries.ListAsync();
		var production = new StubHandler();
		await new TrustlyApiClient(new TrustlyApiSettings { AccessId = "a", AccessKey = "k", Environment = TrustlyEnvironment.Production }, innerHandler: production).Countries.ListAsync();

		Assert.That(sandbox.Requests[0].RequestUri!.Host, Is.EqualTo("sandbox.trustly.one"));
		Assert.That(production.Requests[0].RequestUri!.Host, Is.EqualTo("trustly.one"));
		Assert.That(sandbox.Requests[0].RequestUri!.AbsolutePath, Does.StartWith("/api/v1/"));
	}

	[Test]
	public async Task SignsInWithHttpBasic()
	{
		var stub = new StubHandler();

		await stub.Client().Countries.ListAsync();

		// base64 of "id-1:key-1"
		Assert.That(stub.Requests[0].Headers.Authorization?.Scheme, Is.EqualTo("Basic"));
		Assert.That(stub.Requests[0].Headers.Authorization?.Parameter, Is.EqualTo("aWQtMTprZXktMQ=="));
	}

	[Test]
	public async Task SendsTheIdempotencyKey()
	{
		var stub = new StubHandler();

		await stub.Client().Disputes.CreateAsync(new DisputesCreateRequest(), new TrustlyRequestOptions { IdempotencyKey = "k-1" });

		Assert.That(stub.Requests[0].Header("Idempotency-Key"), Is.EqualTo("k-1"));
	}

	[Test]
	public async Task ReturnsTheErrorListWithoutThrowing()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest,
			"{\"errors\":[{\"domain\":\"d\",\"code\":10,\"location\":\"l\",\"message\":\"Bad request\",\"occurredAt\":1}]}"));

		var result = await stub.Client().Countries.ListAsync();

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
		Assert.That(result.Error!.Code, Is.EqualTo("10"));
		Assert.That(result.Error.Message, Is.EqualTo("Bad request"));
		Assert.That(result.Error.Domain, Is.EqualTo("d"));
	}

	[Test]
	public async Task ReadsAMessageOnlyError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest, "{\"message\":\"nope\"}"));

		var result = await stub.Client().Countries.ListAsync();

		Assert.That(result.Error!.Message, Is.EqualTo("nope"));
	}

	[Test]
	public async Task KeepsTheTextOfAnAnswerThatIsNotAnErrorObject()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadGateway, "gateway down"));

		var result = await stub.Client().Countries.ListAsync();

		Assert.That(result.Error!.Text, Is.EqualTo("gateway down"));
	}

	[Test]
	public void RequiresTheCredentials()
	{
		Assert.Throws<ArgumentException>(() => new TrustlyApiClient(new TrustlyApiSettings { AccessKey = "k" }));
		Assert.Throws<ArgumentException>(() => new TrustlyApiClient(new TrustlyApiSettings { AccessId = "a" }));
	}
}
