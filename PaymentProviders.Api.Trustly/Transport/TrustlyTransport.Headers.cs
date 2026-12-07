using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Trustly.Transport;

internal sealed partial class TrustlyTransport
{
	public IDictionary<string, string> Headers(TrustlyRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(requestOptions?.IdempotencyKey))
			headers["Idempotency-Key"] = requestOptions!.IdempotencyKey!;
		return headers;
	}

	static partial void Annotate(TrustlyResponse response, HttpResponseHeaders headers)
	{
	}

	// { "errors": [ { "domain": "...", "code": 1, "location": "...", "message": "..." } ] } or { "message": "..." }
	private static TrustlyError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is JObject json)
		{
			var first = (json["errors"] as JArray)?.FirstOrDefault() as JObject;
			var result = first != null
				? new TrustlyError { Code = Value(first, "code"), Message = Value(first, "message"), Domain = Value(first, "domain"), Location = Value(first, "location") }
				: new TrustlyError { Message = Value(json, "message") };
			if (result.Code != null || result.Message != null)
				return result;
		}

		return new TrustlyError { Text = string.IsNullOrWhiteSpace(body) ? status.ToString() : body };
	}

	private static TrustlyError Unreadable(string message) => new() { Text = message };

	private static string? Value(JToken? json, string name) =>
		json?[name] is { Type: JTokenType.String or JTokenType.Integer or JTokenType.Float } token ? token.ToString() : null;
}
