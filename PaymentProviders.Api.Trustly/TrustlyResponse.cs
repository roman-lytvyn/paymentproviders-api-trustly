using System.Net;

namespace PaymentProviders.Api.Trustly;

/// <summary>The outcome of one Trustly call. API errors are returned here, not thrown.</summary>
public partial class TrustlyResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Trustly returned, when the call failed.</summary>
	public TrustlyError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
