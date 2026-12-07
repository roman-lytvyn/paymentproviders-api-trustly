namespace PaymentProviders.Api.Trustly;

/// <summary>Headers of a single call.</summary>
public class TrustlyRequestOptions
{
	/// <summary>Sent as <c>Idempotency-Key</c>: a repeated call with the same key returns the first result instead of acting twice. Required to create a dispute.</summary>
	public string? IdempotencyKey { get; set; }
}
