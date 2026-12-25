namespace PaymentProviders.Api.Trustly;

/// <summary>The error Trustly returned: the first entry of the <c>errors</c> list, or the <c>message</c> of the answer.</summary>
public class TrustlyError
{
	/// <summary>The numeric error code.</summary>
	public string? Code { get; set; }

	/// <summary>An explanation of the error.</summary>
	public string? Message { get; set; }

	/// <summary>The part of the system that raised the error.</summary>
	public string? Domain { get; set; }

	/// <summary>Where the error happened.</summary>
	public string? Location { get; set; }

	/// <summary>The text of the answer when it is not an error object.</summary>
	public string? Text { get; set; }

	public override string ToString() => string.Join(": ", new[] { Code, Message ?? Text }.Where(text => !string.IsNullOrEmpty(text)));
}
