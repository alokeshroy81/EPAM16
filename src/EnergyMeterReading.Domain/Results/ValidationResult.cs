namespace EnergyMeterReading.Domain.Results;

/// <summary>
/// Represents the result of a validation operation
/// </summary>
public class ValidationResult
{
    public bool IsValid { get; init; }
    public List<string> Errors { get; init; } = new();

    public static ValidationResult Success() => new() { IsValid = true };

    public static ValidationResult Failure(params string[] errors) => new()
    {
        IsValid = false,
        Errors = errors.ToList()
    };

    public static ValidationResult Failure(List<string> errors) => new()
    {
        IsValid = false,
        Errors = errors
    };
}

/// <summary>
/// Reasons why a meter reading might be rejected
/// </summary>
public enum MeterReadingRejectionReason
{
    InvalidAccountId,
    InvalidDateTime,
    InvalidMeterValue,
    AccountNotFound,
    DuplicateReading,
    OlderThanLatestReading,
    InvalidCsvFormat
}

/// <summary>
/// Details about a failed meter reading
/// </summary>
public record MeterReadingFailure(
    int LineNumber,
    string RawData,
    MeterReadingRejectionReason Reason,
    string ErrorMessage
);
