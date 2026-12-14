using System.ComponentModel.DataAnnotations;

namespace ResilientCustomerApiDotnet9.Options;

public class CustomerApiOptions
{
    public const string SectionName = "CustomerApi";

    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;

    [Range(1, 300)]
    public int TotalTimeoutSeconds { get; set; }

    [Range(1, 120)]
    public int AttemptTimeoutSeconds { get; set; }

    [Range(1, 10)]
    public int MaxRetryAttempts { get; set; }

    [Range(1, 60000)]
    public int RetryDelayMilliseconds { get; set; }

    [Range(0.01, 1.0)]
    public double FailureRatio { get; set; }

    [Range(2, int.MaxValue)]
    public int MinimumThroughput { get; set; }

    [Range(1, 300)]
    public int SamplingDurationSeconds { get; set; }

    [Range(1, 3600)]
    public int BreakDurationSeconds { get; set; }

    [Range(1, int.MaxValue)]
    public int PermitLimit { get; set; }

    [Range(0, int.MaxValue)]
    public int QueueLimit { get; set; }
}