# Trustly API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Ftrustly?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/trustly/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Ftrustly?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/trustly/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Ftrustly%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/trustly/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Trustly)](https://www.nuget.org/packages/PaymentProviders.Api.Trustly)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Trustly)](https://www.nuget.org/packages/PaymentProviders.Api.Trustly)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/trustly/-/blob/main/LICENSE)

A typed client for the Trustly API: transactions, customers, accounts, payments, identity, account data and disputes.

- **Requests authenticated.** The client signs in with your access id and access key (HTTP Basic) and picks the sandbox or the production server.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Trustly's error.
- **Signing included.** `TrustlySignature` computes the `requestSignature` of an establish request and `TrustlyWebhookVerifier` checks notifications.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Trustly
```

## Quick start

1. Trustly issues the access id and the access key (the merchant signing key pair) when it sets up your account; your
   Trustly contact sends them. See the [Trustly developer docs](https://developers.trustly.com/).
2. Establish a transaction. The `requestSignature` is an HMAC of the request fields, in the order Trustly lists them,
   keyed with your access key:

```csharp
using PaymentProviders.Api.Trustly;
using PaymentProviders.Api.Trustly.Models;
using PaymentProviders.Api.Trustly.Signing;

var trustly = TrustlyApiClient.Create(accessId, accessKey);

var reference = Guid.NewGuid().ToString();

var established = await trustly.Transactions.EstablishAsync(new TransactionsEstablishRequest
{
    MerchantId = merchantId,
    AccessId = accessId,
    Amount = "10.00",
    Currency = "USD",
    Description = "Order 1001",
    MerchantReference = reference,
    PaymentType = "Deferred",
    ReturnUrl = "https://shop.example.com/return",
    CancelUrl = "https://shop.example.com/cancel",
    NotificationUrl = "https://shop.example.com/trustly/notifications",
    RequestSignature = TrustlySignature.ForRequest(accessKey, new Dictionary<string, string?>
    {
        ["accessId"] = accessId,
        ["merchantId"] = merchantId,
        ["description"] = "Order 1001",
        ["currency"] = "USD",
        ["amount"] = "10.00",
        ["merchantReference"] = reference,
        ["paymentType"] = "Deferred"
    })
});

if (established.IsSuccess)
    Console.WriteLine(established.Value!.TransactionId);
```

`Create` calls the sandbox unless you pass `TrustlyEnvironment.Production`. Create the client once and share it.

## Common tasks

### Look up a transaction

```csharp
var transaction = await trustly.Transactions.GetAsync(transactionId);

if (transaction.IsSuccess)
    Console.WriteLine(transaction.Value!.Status);
```

### List transactions

```csharp
var transactions = await trustly.Transactions.ListAsync(new TransactionsListOptions { PaymentMerchantReference = reference });
```

### Capture, cancel or refund

```csharp
var captured = await trustly.Transactions.CaptureAsync(transactionId, new TransactionsCaptureRequest { Amount = "10.00" });

var cancelled = await trustly.Transactions.CancelAsync(transactionId, new TransactionsCancelRequest { Message = "Order cancelled" });

var refunded = await trustly.Transactions.RefundAsync(transactionId, new TransactionsRefundRequest { Amount = "5.00" });
```

### List the supported countries

```csharp
var countries = await trustly.Countries.ListAsync();
```

### Open a dispute

Creating a dispute needs an idempotency key. A repeated call with the same key returns the first result instead of acting twice:

```csharp
var dispute = await trustly.Disputes.CreateAsync(new DisputesCreateRequest(), new TrustlyRequestOptions { IdempotencyKey = Guid.NewGuid().ToString() });
```

## Handling responses

Calls return `TrustlyResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Trustly accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Trustly reported (`Code`, `Message`, `Domain`, `Location`), `null` when the call succeeded |

```csharp
var response = await trustly.Transactions.GetAsync(transactionId);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error}");
```

A call that is answered with something other than an error document, or whose body cannot be read, is reported the same
way: `Error.Text` holds the text of the answer.

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var found = await trustly.Transactions.GetAsync(transactionId, cancellationToken: timeout.Token);
```

The environment, the address and the request timeout are settings. The second argument of the constructor takes a
logger and the third takes your own `HttpMessageHandler`, for example for a proxy:

```csharp
var client = new TrustlyApiClient(new TrustlyApiSettings
{
    AccessId = accessId,
    AccessKey = accessKey,
    Environment = TrustlyEnvironment.Production,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Trustly posts a form-encoded notification to the `notificationUrl`. Answer with `200` within 3 seconds; otherwise Trustly
retries every 5 minutes for 12 hours. The signature of the decoded body arrives in the `Authorization` header. Check it
before you trust the body:

```csharp
using PaymentProviders.Api.Trustly.Webhooks;

var verifier = new TrustlyWebhookVerifier(accessKey);

app.MapPost("/trustly/notifications", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    if (!verifier.Verify(body, request.Headers["Authorization"]))
        return Results.Unauthorized();

    var notification = TrustlyNotificationReader.Parse(body);

    if (notification.EventType == TrustlyWebhookEventTypes.Authorize)
    {
        // handle notification.ObjectId
    }

    return Results.Ok();
});
```

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var trustly = new TrustlyApiClient(settings, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your credentials and your customers' data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Trustly account:

```
dotnet test PaymentProviders.Api.Trustly.UnitTests
```

The integration tests call the Trustly sandbox. Provide the credentials of a sandbox application through the
TRUSTLY_ACCESS_ID, TRUSTLY_ACCESS_KEY and TRUSTLY_MERCHANT_ID environment variables (or a JSON file with accessId,
accessKey and merchantId members, named by TRUSTLY_KEY_FILE) and run:

```
dotnet test PaymentProviders.Api.Trustly.IntegrationTests
```

Without credentials these tests are skipped. The webhook test additionally needs WEBHOOK_INBOX_URL and
WEBHOOK_INBOX_TOKEN: it establishes a transaction that points at a public inbox, cancels it, waits for the real
notification and checks its signature.

Every endpoint of the client is called, or listed with the reason in SandboxLimits.cs; the run writes
endpoints.txt with one line per endpoint, and the endpoints badge above is built from it. Notification event types that a
test cannot trigger are listed with their reason in WebhookLimits.cs.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because Trustly test accounts are created by its integration support, which did not respond to the request. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](LICENSE)
