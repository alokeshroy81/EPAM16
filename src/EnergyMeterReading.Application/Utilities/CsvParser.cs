namespace EnergyMeterReading.Application.Utilities;

/// <summary>
/// Flexible CSV parser that can handle various separators and quoted fields
/// </summary>
public static class CsvParser
{
    /// <summary>
    /// Common CSV separator characters
    /// </summary>
    private static readonly char[] CommonSeparators = { ',', ';', '\t', '|', ':' };

    /// <summary>
    /// Detects the separator used in a CSV file by analyzing the header line
    /// </summary>
    /// <param name="headerLine">The header line of the CSV file</param>
    /// <returns>The detected separator character</returns>
    public static char DetectSeparator(string headerLine)
    {
        if (string.IsNullOrWhiteSpace(headerLine))
            return ','; // Default to comma

        // Count occurrences of each separator
        var separatorCounts = new Dictionary<char, int>();

        foreach (var separator in CommonSeparators)
        {
            separatorCounts[separator] = CountOccurrences(headerLine, separator);
        }

        // Return the separator with the most occurrences
        // This assumes the header has multiple columns
        var mostCommon = separatorCounts
            .Where(kvp => kvp.Value > 0)
            .OrderByDescending(kvp => kvp.Value)
            .FirstOrDefault();

        return mostCommon.Key != default ? mostCommon.Key : ',';
    }

    /// <summary>
    /// Parses a CSV line with the specified separator, handling quoted fields
    /// </summary>
    /// <param name="line">The CSV line to parse</param>
    /// <param name="separator">The separator character</param>
    /// <returns>Array of field values</returns>
    public static string[] ParseLine(string line, char separator)
    {
        if (string.IsNullOrEmpty(line))
            return Array.Empty<string>();

        var fields = new List<string>();
        var currentField = new System.Text.StringBuilder();
        var insideQuotes = false;
        var previousChar = '\0';

        for (int i = 0; i < line.Length; i++)
        {
            var currentChar = line[i];

            if (currentChar == '"')
            {
                // Handle escaped quotes (double quotes)
                if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    currentField.Append('"');
                    i++; // Skip the next quote
                }
                else
                {
                    // Toggle quote state
                    insideQuotes = !insideQuotes;
                }
            }
            else if (currentChar == separator && !insideQuotes)
            {
                // End of field
                fields.Add(currentField.ToString().Trim());
                currentField.Clear();
            }
            else
            {
                currentField.Append(currentChar);
            }

            previousChar = currentChar;
        }

        // Add the last field
        fields.Add(currentField.ToString().Trim());

        return fields.ToArray();
    }

    /// <summary>
    /// Parses a CSV line with automatic separator detection
    /// Note: This method is less efficient as it detects separator for each line
    /// Use ParseLine with a pre-detected separator for better performance
    /// </summary>
    /// <param name="line">The CSV line to parse</param>
    /// <returns>Array of field values</returns>
    public static string[] ParseLineAuto(string line)
    {
        var separator = DetectSeparator(line);
        return ParseLine(line, separator);
    }

    /// <summary>
    /// Counts occurrences of a character in a string, ignoring quoted sections
    /// </summary>
    private static int CountOccurrences(string text, char character)
    {
        int count = 0;
        bool insideQuotes = false;

        foreach (var ch in text)
        {
            if (ch == '"')
            {
                insideQuotes = !insideQuotes;
            }
            else if (ch == character && !insideQuotes)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Validates that a line has the expected number of fields
    /// </summary>
    /// <param name="fields">The parsed fields</param>
    /// <param name="expectedCount">Expected number of fields</param>
    /// <returns>True if valid, false otherwise</returns>
    public static bool ValidateFieldCount(string[] fields, int expectedCount)
    {
        return fields.Length >= expectedCount;
    }
}
