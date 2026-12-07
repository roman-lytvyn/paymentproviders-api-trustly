using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Trustly.Signing;

/// <summary>The hash used for a request or notification signature.</summary>
public enum TrustlyHashAlgorithm
{
	/// <summary>HMAC-SHA1, the default; the signature carries no prefix.</summary>
	HmacSha1,

	/// <summary>HMAC-SHA512; the signature is prefixed with <c>HmacSHA512:</c>.</summary>
	HmacSha512
}

/// <summary>
/// Computes the <c>requestSignature</c> of an establish request: the Base64 HMAC of <c>name=value</c> pairs joined with <c>&amp;</c>,
/// in the fixed order Trustly lists, keyed with the access key. Fields that are absent are left out.
/// </summary>
public static class TrustlySignature
{
	/// <summary>The fields that take part in the signature, in the order they must appear.</summary>
	public static readonly IReadOnlyList<string> FieldOrder = new[]
	{
		"accessId", "merchantId", "description", "currency", "amount", "displayAmount", "minimumBalance", "merchantReference", "paymentType", "timeZone",
		"recurrence.startDate", "recurrence.endDate", "recurrence.frequency", "recurrence.frequencyUnit", "recurrence.frequencyUnitType", "recurrence.recurringAmount", "recurrence.automaticCapture",
		"verification.status", "verification.verifyCustomer",
		"customer.customerId", "customer.externalId", "customer.name", "customer.vip", "customer.taxId", "customer.driverLicense.number", "customer.driverLicense.state",
		"customer.address.address1", "customer.address.address2", "customer.address.city", "customer.address.state", "customer.address.zip", "customer.address.country",
		"customer.phone", "customer.email", "customer.balance", "customer.currency", "customer.enrollDate", "customer.externalTier", "customer.externalTierTrustScore", "customer.dateOfBirth",
		"account.nameOnAccount", "account.name", "account.type", "account.profile", "account.accountNumber", "account.routingNumber",
		"beneficiary.name", "beneficiary.taxId", "beneficiary.address.address1", "beneficiary.address.city", "beneficiary.address.state", "beneficiary.address.zip", "beneficiary.address.country", "beneficiary.dateOfBirth",
		"beneficiaryAccount.iban", "beneficiaryAccount.paymentProvider.name", "beneficiaryAccount.paymentProvider.routingNumber", "beneficiaryAccount.paymentProvider.swift", "beneficiaryAccount.paymentProvider.country",
		"transactionId", "onlinePPSubtype",
		"customer.customData.payins.volume30Days", "customer.customData.payins.volume90Days", "customer.customData.payins.volume365Days",
		"customer.customData.payouts.volume30Days", "customer.customData.payouts.volume90Days", "customer.customData.payouts.volume365Days"
	};

	/// <summary>The string that is signed: the present fields, in the fixed order, as <c>name=value</c> joined with <c>&amp;</c>.</summary>
	/// <param name="fields">The request fields by dotted name, such as <c>customer.address.city</c>. Names that take no part in the signature are ignored.</param>
	public static string Canonical(IDictionary<string, string?> fields)
	{
		if (fields == null)
			throw new ArgumentNullException(nameof(fields));

		return string.Join("&", FieldOrder.Where(name => fields.TryGetValue(name, out var value) && value != null).Select(name => name + "=" + fields[name]));
	}

	/// <summary>The <c>requestSignature</c> of the fields.</summary>
	/// <param name="accessKey">The access key of the application.</param>
	/// <param name="fields">The request fields by dotted name; booleans as <c>true</c> or <c>false</c>.</param>
	/// <param name="algorithm">The hash to use; HMAC-SHA1 when omitted.</param>
	public static string ForRequest(string accessKey, IDictionary<string, string?> fields, TrustlyHashAlgorithm algorithm = TrustlyHashAlgorithm.HmacSha1) =>
		Sign(accessKey, Canonical(fields), algorithm);

	/// <summary>Signs a string: the Base64 HMAC, prefixed with the algorithm name for anything but HMAC-SHA1.</summary>
	public static string Sign(string accessKey, string text, TrustlyHashAlgorithm algorithm = TrustlyHashAlgorithm.HmacSha1)
	{
		if (string.IsNullOrEmpty(accessKey))
			throw new ArgumentException("An access key is required.", nameof(accessKey));

		var key = Encoding.UTF8.GetBytes(accessKey);
		var data = Encoding.UTF8.GetBytes(text ?? "");
		if (algorithm == TrustlyHashAlgorithm.HmacSha512)
		{
			using var hmac512 = new HMACSHA512(key);
			return "HmacSHA512:" + Convert.ToBase64String(hmac512.ComputeHash(data));
		}

		using var hmac = new HMACSHA1(key);
		return Convert.ToBase64String(hmac.ComputeHash(data));
	}
}
