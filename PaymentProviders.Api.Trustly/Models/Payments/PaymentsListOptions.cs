using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Payments.ListAsync</c>.</summary>
public class PaymentsListOptions
{
    /// <summary>Returns payments of this Payment Type. It is possible to filter by multiple values by repeating this argument.</summary>
    public IEnumerable<string>? PaymentType { get; set; }

    /// <summary>Returns transactions of the payments associated with this merchant reference.</summary>
    public string? MerchantReference { get; set; }

    /// <summary>Returns transactions of the payments at this payment Authorization Status.</summary>
    public IEnumerable<string>? AuthorizationStatus { get; set; }

    /// <summary>Returns transactions of the payments at this payment Verification Status.</summary>
    public IEnumerable<string>? VerificationStatus { get; set; }

    /// <summary>Returns payments of this identification.</summary>
    public string? PaymentId { get; set; }

    /// <summary>Returns payments by this merchant identification.</summary>
    public string? MerchantMerchantId { get; set; }

    /// <summary>Returns payments by description.</summary>
    public string? Description { get; set; }

    /// <summary>Returns payments by this payment provider identification.</summary>
    public string? PaymentProviderPaymentProviderId { get; set; }

    /// <summary>Returns payments by this customer identification.</summary>
    public string? CustomerCustomerId { get; set; }

    /// <summary>Returns payments by this fingerprint.</summary>
    public string? Fingerprint { get; set; }

    /// <summary>Returns payments after this creation date</summary>
    public string? CreatedAtStart { get; set; }

    /// <summary>Returns payments before this creation date</summary>
    public string? CreatedAtEnd { get; set; }

    /// <summary>Returns payments after this update date</summary>
    public string? UpdatedAtStart { get; set; }

    /// <summary>Returns payments before this update date</summary>
    public string? UpdatedAtEnd { get; set; }

    /// <summary>Returns payments for that minimum amount.</summary>
    public string? AmountMin { get; set; }

    /// <summary>Returns payments for that maximum amount.</summary>
    public string? AmountMax { get; set; }

    /// <summary>Returns payments for that minimum paid.</summary>
    public string? PaidMin { get; set; }

    /// <summary>Returns payments for that maximum paid.</summary>
    public string? PaidMax { get; set; }

    /// <summary>Returns payments with this minimum refund amount.</summary>
    public string? RefundedMin { get; set; }

    /// <summary>Returns payments with this maximum refund amount.</summary>
    public string? RefundedMax { get; set; }

    /// <summary>List payments by order field.</summary>
    public string? OrderBy { get; set; }

    /// <summary>Returns payments by this sort order</summary>
    public string? SortOrder { get; set; }

    /// <summary>Returns payments from that offset</summary>
    public string? StartIndex { get; set; }

    /// <summary>Returns the maximum number of payments specified by this field</summary>
    public string? Count { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .AddEach("paymentType", PaymentType)
            .Add("merchantReference", MerchantReference)
            .AddEach("authorization.status", AuthorizationStatus)
            .AddEach("verification.status", VerificationStatus)
            .Add("paymentId", PaymentId)
            .Add("merchant.merchantId", MerchantMerchantId)
            .Add("description", Description)
            .Add("paymentProvider.paymentProviderId", PaymentProviderPaymentProviderId)
            .Add("customer.customerId", CustomerCustomerId)
            .Add("fingerprint", Fingerprint)
            .Add("createdAt.start", CreatedAtStart)
            .Add("createdAt.end", CreatedAtEnd)
            .Add("updatedAt.start", UpdatedAtStart)
            .Add("updatedAt.end", UpdatedAtEnd)
            .Add("amount.min", AmountMin)
            .Add("amount.max", AmountMax)
            .Add("paid.min", PaidMin)
            .Add("paid.max", PaidMax)
            .Add("refunded.min", RefundedMin)
            .Add("refunded.max", RefundedMax)
            .Add("orderBy", OrderBy)
            .Add("sortOrder", SortOrder)
            .Add("startIndex", StartIndex)
            .Add("count", Count)
            .Values;
}
