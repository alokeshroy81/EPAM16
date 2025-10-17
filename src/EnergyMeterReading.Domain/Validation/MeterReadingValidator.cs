using System.Globalization;
using System.Text.RegularExpressions;
using EnergyMeterReading.Domain.Constants;

namespace EnergyMeterReading.Domain.Validation;

/// <summary>
/// Validates meter reading data according to business rules
/// </summary>
public static class MeterReadingValidator
{
    /// <summary>
    /// Validates that a meter reading value string matches the required format
    /// </summary>
    /// <param name="value">The string value to validate</param>
    /// <param name="meterReadValue">The parsed integer value if valid</param>
    /// <returns>True if valid, false otherwise</returns>
    public static bool IsValidMeterReadValue(string value, out int meterReadValue)
    {
        meterReadValue = 0;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        value = value.Trim();

        // Check format: must be 1-5 digits
        if (!Regex.IsMatch(value, MeterReadingConstants.MeterReadingValuePattern))
            return false;

        // Parse and validate range
        if (!int.TryParse(value, out meterReadValue))
            return false;

        return meterReadValue >= MeterReadingConstants.MinMeterReadingValue &&
               meterReadValue <= MeterReadingConstants.MaxMeterReadingValue;
    }

    /// <summary>
    /// Validates and parses a datetime string from CSV format
    /// </summary>
    /// <param name="dateTimeString">The string to parse</param>
    /// <param name="dateTime">The parsed DateTime if valid</param>
    /// <returns>True if valid and parsed successfully</returns>
    public static bool TryParseDateTime(string dateTimeString, out DateTime dateTime)
    {
        return DateTime.TryParseExact(
            dateTimeString,
            MeterReadingConstants.CsvDateTimeFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out dateTime);
    }

    /// <summary>
    /// Validates that a new reading is not older than the latest existing reading
    /// </summary>
    /// <param name="newReadingDateTime">The new reading's datetime</param>
    /// <param name="latestReadingDateTime">The latest existing reading's datetime (can be null)</param>
    /// <returns>True if valid (newer than latest or no latest exists)</returns>
    public static bool IsNotOlderThanLatestReading(DateTime newReadingDateTime, DateTime? latestReadingDateTime)
    {
        if (latestReadingDateTime == null)
            return true;

        return newReadingDateTime >= latestReadingDateTime.Value;
    }

    /// <summary>
    /// Validates that an account ID is positive
    /// </summary>
    public static bool IsValidAccountId(int accountId)
    {
        return accountId > 0;
    }
}
