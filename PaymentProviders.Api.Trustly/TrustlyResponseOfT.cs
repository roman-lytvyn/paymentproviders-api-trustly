namespace PaymentProviders.Api.Trustly;

/// <summary>The outcome of a Trustly call that answers with a body.</summary>
public class TrustlyResponse<T> : TrustlyResponse
{
	/// <summary>The parsed body of a successful call; empty when Trustly answered without one.</summary>
	public T? Value { get; set; }
}
