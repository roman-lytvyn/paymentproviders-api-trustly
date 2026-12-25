using System.Collections.Generic;
using PaymentProviders.Api.Trustly.Transport;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Optional query parameters of <c>Transactions.ListAsync</c>.</summary>
public class TransactionsListOptions
{
    /// <summary>Returns transactions of this Transaction Type. It is possible to filter by multiple values by repeating this argument.</summary>
    public IEnumerable<string>? TransactionType { get; set; }

    /// <summary>Returns transactions that currently have this Transaction Status. It is possible to filter by multiple values by repeating this argument.</summary>
    public IEnumerable<string>? TransactionStatus { get; set; }

    /// <summary>Returns transactions that belongs to this original transaction identifier.</summary>
    public string? OriginalTransactionId { get; set; }

    /// <summary>Returns transactions of the payment specified by this payment ID.</summary>
    public string? PaymentPaymentId { get; set; }

    /// <summary>Returns transactions of the payments of this Payment Type. It is possible to filter by multiple values by repeating this argument.</summary>
    public IEnumerable<string>? PaymentPaymentType { get; set; }

    /// <summary>Returns transactions of the payments associated with this merchant reference.</summary>
    public string? PaymentMerchantReference { get; set; }

    /// <summary>Returns transactions of the payments at this payment Verification Status.</summary>
    public decimal? PaymentVerificationStatus { get; set; }

    /// <summary>Returns transactions of the payment specified by this payment provider status code.</summary>
    public string? PaymentProviderTransactionPpTrxStatusCode { get; set; }

    /// <summary>Returns transactions by this order field</summary>
    public string? OrderBy { get; set; }

    /// <summary>Returns transactions by this sort order</summary>
    public string? SortOrder { get; set; }

    /// <summary>Returns transactions from that offset</summary>
    public string? StartIndex { get; set; }

    /// <summary>Returns the maximum number of transactions specified by this field</summary>
    public string? Count { get; set; }

    /// <summary>Returns transactions for that minimum amount.</summary>
    public string? AmountMin { get; set; }

    /// <summary>Returns transactions for that maximum amount.</summary>
    public string? AmountMax { get; set; }

    /// <summary>Returns transactions for that minimum paid.</summary>
    public string? PaidMin { get; set; }

    /// <summary>Returns transactions for that maximum paid.</summary>
    public string? PaidMax { get; set; }

    /// <summary>Returns transactions with this minimum refund amount.</summary>
    public string? RefundedMin { get; set; }

    /// <summary>Returns transactions with this maximum refund amount.</summary>
    public string? RefundedMax { get; set; }

    /// <summary>Returns transactions after this creation date</summary>
    public string? CreatedAtStart { get; set; }

    /// <summary>Returns transactions before this creation date</summary>
    public string? CreatedAtEnd { get; set; }

    /// <summary>Returns transactions after this update date</summary>
    public string? UpdatedAtStart { get; set; }

    /// <summary>Returns transactions before this update date</summary>
    public string? UpdatedAtEnd { get; set; }

    /// <summary>Returns transactions after this processing date</summary>
    public string? ProcessedAtStart { get; set; }

    /// <summary>Returns transactions before this processing date</summary>
    public string? ProcessedAtEnd { get; set; }

    /// <summary>Returns transactions after this completion date</summary>
    public string? CompletedAtStart { get; set; }

    /// <summary>Returns transactions before this completion date</summary>
    public string? CompletedAtEnd { get; set; }

    /// <summary>Returns transactions of the payment specified by this payment provider id.</summary>
    public string? PaymentProviderTransactionPaymentProviderTransactionId { get; set; }

    /// <summary>Returns transactions with this payment description</summary>
    public string? PaymentDescription { get; set; }

    /// <summary>Returns transactions with this payment fingerprint</summary>
    public string? PaymentFingerprint { get; set; }

    /// <summary>Returns transactions of the payment specified by this merchant identification.</summary>
    public string? PaymentMerchantMerchantId { get; set; }

    /// <summary>Returns transactions by this payment provider identification.</summary>
    public string? PaymentPaymentProviderPaymentProviderId { get; set; }

    /// <summary>Returns transactions of the payments at this payment Authorization Status.</summary>
    public IEnumerable<string>? PaymentAuthorizationStatus { get; set; }

    /// <summary>Returns transactions of the payment specified by this payment provider identification.</summary>
    public string? PaymentFiAccountProviderId { get; set; }

    /// <summary>Returns transactions of the payment specified by account number.</summary>
    public string? PaymentFiAccountAccountNumber { get; set; }

    /// <summary>Returns transactions of the payment specified by routing number.</summary>
    public string? PaymentFiAccountRoutingNumber { get; set; }

    /// <summary>Returns transactions of the payment if account is verified.</summary>
    public bool? PaymentFiAccountVerified { get; set; }

    /// <summary>Returns transactions with this IP address</summary>
    public string? IpAddr { get; set; }

    /// <summary>Returns transactions with this routing number</summary>
    public string? RoutingNumber { get; set; }

    /// <summary>Returns transactions with this account number</summary>
    public string? AccountNumber { get; set; }

    /// <summary>Returns transactions with this customer name</summary>
    public string? CustomerName { get; set; }

    /// <summary>Returns transactions of the payment specified by customer name.</summary>
    public string? PaymentCustomerName { get; set; }

    /// <summary>Returns transactions of the payment specified by customer external identification.</summary>
    public string? PaymentCustomerExternalId { get; set; }

    /// <summary>Returns transactions bypassing the portal user.</summary>
    public bool? IgnoreUserPortalTransactions { get; set; }

    /// <summary>Returns transactions of the payment provider specified by framework.</summary>
    public string? PaymentPaymentProviderFramework { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        TrustlyQuery.From(null)
            .AddEach("transactionType", TransactionType)
            .AddEach("transactionStatus", TransactionStatus)
            .Add("originalTransactionId", OriginalTransactionId)
            .Add("payment.paymentId", PaymentPaymentId)
            .AddEach("payment.paymentType", PaymentPaymentType)
            .Add("payment.merchantReference", PaymentMerchantReference)
            .Add("payment.verification.status", PaymentVerificationStatus)
            .Add("paymentProviderTransaction.ppTrxStatusCode", PaymentProviderTransactionPpTrxStatusCode)
            .Add("orderBy", OrderBy)
            .Add("sortOrder", SortOrder)
            .Add("startIndex", StartIndex)
            .Add("count", Count)
            .Add("amount.min", AmountMin)
            .Add("amount.max", AmountMax)
            .Add("paid.min", PaidMin)
            .Add("paid.max", PaidMax)
            .Add("refunded.min", RefundedMin)
            .Add("refunded.max", RefundedMax)
            .Add("createdAt.start", CreatedAtStart)
            .Add("createdAt.end", CreatedAtEnd)
            .Add("updatedAt.start", UpdatedAtStart)
            .Add("updatedAt.end", UpdatedAtEnd)
            .Add("processedAt.start", ProcessedAtStart)
            .Add("processedAt.end", ProcessedAtEnd)
            .Add("completedAt.start", CompletedAtStart)
            .Add("completedAt.end", CompletedAtEnd)
            .Add("paymentProviderTransaction.paymentProviderTransactionId", PaymentProviderTransactionPaymentProviderTransactionId)
            .Add("payment.description", PaymentDescription)
            .Add("payment.fingerprint", PaymentFingerprint)
            .Add("payment.merchant.merchantId", PaymentMerchantMerchantId)
            .Add("payment.paymentProvider.paymentProviderId", PaymentPaymentProviderPaymentProviderId)
            .AddEach("payment.authorization.status", PaymentAuthorizationStatus)
            .Add("payment.fiAccount.providerId", PaymentFiAccountProviderId)
            .Add("payment.fiAccount.accountNumber", PaymentFiAccountAccountNumber)
            .Add("payment.fiAccount.routingNumber", PaymentFiAccountRoutingNumber)
            .Add("payment.fiAccount.verified", PaymentFiAccountVerified)
            .Add("ipAddr", IpAddr)
            .Add("routingNumber", RoutingNumber)
            .Add("accountNumber", AccountNumber)
            .Add("customerName", CustomerName)
            .Add("payment.customer.name", PaymentCustomerName)
            .Add("payment.customer.externalId", PaymentCustomerExternalId)
            .Add("ignoreUserPortalTransactions", IgnoreUserPortalTransactions)
            .Add("payment.paymentProvider.framework", PaymentPaymentProviderFramework)
            .Values;
}
