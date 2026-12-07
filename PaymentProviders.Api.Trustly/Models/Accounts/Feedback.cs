using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>The resulting feedback of an ACH transaction</summary>
public class Feedback
{
    /// <summary>The merchant reference of the payment.</summary>
    [JsonProperty("externalId")]
    public string? ExternalId { get; set; }

    /// <summary>The final status of the payment operation: * <c>2</c>: Authorized * <c>3</c>: Processed * <c>4</c>: Completed * <c>5</c>: Failed * <c>6</c>: Expired * <c>7</c>: Canceled * <c>9</c>: Disputed * <c>10</c>: Reversed * <c>13</c>: Voided</summary>
    /// <seealso cref="FeedbackStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The ACH return code. Example: * <c>R01</c>: Insufficient Fund * <c>R04</c>: Invalid Account Number * <c>R16</c>: Account Frozen</summary>
    [JsonProperty("subStatus")]
    public string? SubStatus { get; set; }

    /// <summary>Unrestricted field to inform any description about the payment.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The Unix Timestamp (epoch) in ms of when the payment was sent to ACH.</summary>
    [JsonProperty("submissionDate")]
    public decimal? SubmissionDate { get; set; }

    /// <summary>The Unix Timestamp (epoch) in ms of when ACH provided a return.</summary>
    [JsonProperty("returnDate")]
    public decimal? ReturnDate { get; set; }

    /// <summary>The amount of the payment. (10 characters with support for 2 decimal places)</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>3-letter ISO Currency Code. Currently only USD is supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
