namespace EnergyMeterReading.Domain.Constants;

/// <summary>
/// Constants for meter reading validation and processing
/// </summary>
public static class MeterReadingConstants
{
    /// <summary>
    /// Maximum number of digits allowed in a meter reading value
    /// </summary>
    public const int MaxMeterReadingDigits = 5;

    /// <summary>
    /// Maximum value for a meter reading (99999)
    /// </summary>
    public const int MaxMeterReadingValue = 99999;

    /// <summary>
    /// Minimum value for a meter reading
    /// </summary>
    public const int MinMeterReadingValue = 0;

    /// <summary>
    /// Date time format expected in CSV files
    /// </summary>
    public const string CsvDateTimeFormat = "dd/MM/yyyy HH:mm";

    /// <summary>
    /// Regular expression pattern for validating meter reading values
    /// Must be 1 to 5 digits
    /// </summary>
    public const string MeterReadingValuePattern = @"^\d{1,5}$";

    /// <summary>
    /// Expected number of columns in CSV file
    /// </summary>
    public const int ExpectedCsvColumnCount = 3;

    /// <summary>
    /// Maximum file size for CSV uploads (10 MB)
    /// </summary>
    public const long MaxUploadFileSizeBytes = 10 * 1024 * 1024;
}
