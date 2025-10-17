namespace EnergyMeterReading.Application.DTOs;

/// <summary>
/// Result of uploading and processing meter readings from CSV
/// </summary>
public class MeterReadingUploadResult
{
    /// <summary>
    /// Number of readings successfully processed and saved
    /// </summary>
    public int SuccessfulReadings { get; set; }

    /// <summary>
    /// Number of readings that failed validation or processing
    /// </summary>
    public int FailedReadings { get; set; }

    /// <summary>
    /// Total number of readings processed (excluding header)
    /// </summary>
    public int TotalReadings => SuccessfulReadings + FailedReadings;

    /// <summary>
    /// Optional: Detailed information about failed readings
    /// </summary>
    public List<FailedReadingDetail>? FailedReadingDetails { get; set; }
}

/// <summary>
/// Details about a reading that failed to process
/// </summary>
public class FailedReadingDetail
{
    public int LineNumber { get; set; }
    public string? AccountId { get; set; }
    public string? DateTime { get; set; }
    public string? MeterValue { get; set; }
    public string Reason { get; set; } = string.Empty;
}