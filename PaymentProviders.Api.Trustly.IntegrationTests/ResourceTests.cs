namespace PaymentProviders.Api.Trustly.IntegrationTests;

public class CatalogTests : TestsBase
{
	[Test]
	public async Task Countries_AreListed() => Ok(await Api.Countries.ListAsync());

	[Test]
	public async Task PaymentProviders_AreListed() => Ok(await Api.PaymentProviders.ListAsync());

	[Test]
	public async Task Payments_AreListed() => Ok(await Api.Payments.ListAsync());

	[Test]
	public async Task Transactions_AreListed() => Ok(await Api.Transactions.ListAsync());

	[Test]
	public async Task UnknownTransaction_IsRefused() => Refused(await Api.Transactions.GetAsync("0"));

	[Test]
	public async Task UnknownPayment_IsRefused() => Refused(await Api.Payments.GetAsync("0"));
}

public class CustomersTests : TestsBase
{
	[Test]
	public async Task Customer_IsCreatedUpdatedReadAndFound()
	{
		var externalId = Unique("customer");
		var email = $"jane.doe.{Guid.NewGuid().ToString("N")[..8]}@example.com";

		var created = Ok(await Api.Customers.CreateOrUpdateAsync(new Customer { Name = "Jane Doe", Email = email }, new CustomersCreateOrUpdateOptions { ExternalId = externalId }));
		var customerId = created.Customer!.CustomerId!;

		Ok(await Api.Customers.UpdateAsync(customerId, new Customer { Name = "Jane Roe", Email = email }));
		Assert.That(Ok(await Api.Customers.GetAsync(customerId)).Customer!.CustomerId, Is.EqualTo(customerId));
		Ok(await Api.Customers.ListAsync(new CustomersListOptions { ExternalId = externalId }));
		Ok(await Api.Customers.LookupAsync(email));
	}
}

public class TransactionTests : TestsBase
{
	[Test]
	public async Task Transaction_IsEstablishedReadAndCancelled()
	{
		var established = await EstablishAsync();
		Assert.That(established.TransactionId, Is.Not.Empty);

		Assert.That(Ok(await Api.Transactions.GetAsync(established.TransactionId!)).TransactionId, Is.EqualTo(established.TransactionId));
		Ok(await Api.Transactions.CancelAsync(established.TransactionId!, new TransactionsCancelRequest { MerchantReference = established.MerchantReference }));
	}
}
