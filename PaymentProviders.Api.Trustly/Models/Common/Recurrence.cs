using Newtonsoft.Json;

namespace PaymentProviders.Api.Trustly.Models;

/// <summary>Recurring payment options</summary>
public class Recurrence
{
    /// <summary>Recurring payment start date as a UNIX timestamp.</summary>
    [JsonProperty("startDate")]
    public string? StartDate { get; set; }

    /// <summary>Recurring payment end date as a UNIX timestamp.</summary>
    [JsonProperty("endDate")]
    public string? EndDate { get; set; }

    /// <summary>When the next capture will be issued if using automatic captures as a UNIX timestamp.</summary>
    [JsonProperty("nextOccurrence")]
    public string? NextOccurrence { get; set; }

    /// <summary>Recurring payment amount. (maximum of 10 characters with support for 2 decimal places)</summary>
    [JsonProperty("recurringAmount")]
    public string? RecurringAmount { get; set; }

    /// <summary>Any debt amount settlement done outside of the Trustly like discounts or when consumers pays one recurring debt using another payment method like traditional checks or credit cards. (maximum of 10 characters with support for 2 decimal places)</summary>
    [JsonProperty("debtSettlement")]
    public string? DebtSettlement { get; set; }

    /// <summary>How many payments per frequencyUnit. Defaults to 1. Example: To define 2 recurring payments every 3 months set: frequency=2, frequencyUnit=3 and frequencyUnitType=3.</summary>
    [JsonProperty("frequency")]
    public long? Frequency { get; set; }

    /// <summary>Defines with frequencyUnitType the interval of the frequency of payments.</summary>
    [JsonProperty("frequencyUnit")]
    public decimal? FrequencyUnit { get; set; }

    /// <summary>Frequency Unit Type</summary>
    /// <seealso cref="RecurrenceFrequencyUnitType"/>
    [JsonProperty("frequencyUnitType")]
    public string? FrequencyUnitType { get; set; }

    /// <summary>If true, payment captures are issued automatically.</summary>
    [JsonProperty("automaticCapture")]
    public bool? AutomaticCapture { get; set; }

    [JsonProperty("recurrenceId")]
    public string? RecurrenceId { get; set; }
}
