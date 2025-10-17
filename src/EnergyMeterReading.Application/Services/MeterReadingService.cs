using EnergyMeterReading.Application.DTOs;
using EnergyMeterReading.Application.Utilities;
using EnergyMeterReading.Domain.Entities;
using EnergyMeterReading.Domain.Interfaces;
using EnergyMeterReading.Domain.Validation;
using Microsoft.Extensions.Logging;

namespace EnergyMeterReading.Application.Services;

/// <summary>
/// Service for processing and managing meter readings
/// </summary>
public class MeterReadingService
{
    private readonly IMeterReadingRepository _meterReadingRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ILogger<MeterReadingService> _logger;

    public MeterReadingService(
        IMeterReadingRepository meterReadingRepository,
        IAccountRepository accountRepository,
        ILogger<MeterReadingService> logger)
    {
        _meterReadingRepository = meterReadingRepository;
        _accountRepository = accountRepository;
        _logger = logger;
    }

    /// <summary>
    /// Processes a CSV file containing meter readings
    /// </summary>
    /// <param name="csvStream">Stream containing the CSV data</param>
    /// <param name="includeFailureDetails">Whether to include detailed failure information</param>
    /// <returns>Result containing success/failure counts and optional details</returns>
    public async Task<MeterReadingUploadResult> ProcessMeterReadingCsvAsync(
        Stream csvStream,
        bool includeFailureDetails = false)
    {
        _logger.LogInformation("Starting meter reading CSV processing");

        var result = new MeterReadingUploadResult
        {
            FailedReadingDetails = includeFailureDetails ? new List<FailedReadingDetail>() : null
        };

        var lineNumber = 0;
        char separator = ','; // Default separator

        try
        {
            using var reader = new StreamReader(csvStream);

            // Read and analyze header line to detect separator
            string? headerLine = await reader.ReadLineAsync();
            lineNumber++;

            if (string.IsNullOrWhiteSpace(headerLine))
            {
                _logger.LogWarning("CSV file is empty or has no header");
                return result;
            }

            // Detect the separator from the header
            separator = CsvParser.DetectSeparator(headerLine);
            _logger.LogInformation("Detected CSV separator: '{Separator}'", separator);

            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                lineNumber++;

                if (string.IsNullOrWhiteSpace(line))
                {
                    _logger.LogDebug("Skipping empty line {LineNumber}", lineNumber);
                    continue;
                }

                var parts = CsvParser.ParseLine(line, separator);

                if (await ProcessMeterReadingLineAsync(parts, lineNumber, result))
                {
                    result.SuccessfulReadings++;
                }
                else
                {
                    result.FailedReadings++;
                }
            }

            await _meterReadingRepository.SaveChangesAsync();

            _logger.LogInformation(
                "Completed processing. Successful: {Successful}, Failed: {Failed}",
                result.SuccessfulReadings,
                result.FailedReadings);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing CSV at line {LineNumber}", lineNumber);
            throw new InvalidOperationException($"Failed to process CSV file at line {lineNumber}", ex);
        }
    }

    /// <summary>
    /// Processes a single meter reading line from the CSV
    /// </summary>
    private async Task<bool> ProcessMeterReadingLineAsync(
        string[] parts,
        int lineNumber,
        MeterReadingUploadResult result)
    {
        // Validate column count
        if (parts.Length < 3)
        {
            AddFailureDetail(result, lineNumber, parts, "Invalid CSV format: insufficient columns");
            _logger.LogDebug("Line {LineNumber}: Invalid column count", lineNumber);
            return false;
        }

        var accountIdString = parts[0];
        var dateTimeString = parts[1];
        var meterValueString = parts[2];

        // Validate account ID
        if (!int.TryParse(accountIdString, out int accountId) || !MeterReadingValidator.IsValidAccountId(accountId))
        {
            AddFailureDetail(result, lineNumber, parts, "Invalid account ID");
            _logger.LogDebug("Line {LineNumber}: Invalid account ID '{AccountId}'", lineNumber, accountIdString);
            return false;
        }

        // Validate date time
        if (!MeterReadingValidator.TryParseDateTime(dateTimeString, out DateTime dateTime))
        {
            AddFailureDetail(result, lineNumber, parts, "Invalid date/time format");
            _logger.LogDebug("Line {LineNumber}: Invalid datetime '{DateTime}'", lineNumber, dateTimeString);
            return false;
        }

        // Validate meter read value
        if (!MeterReadingValidator.IsValidMeterReadValue(meterValueString, out int meterReadValue))
        {
            AddFailureDetail(result, lineNumber, parts, "Invalid meter value (must be 0-99999)");
            _logger.LogDebug("Line {LineNumber}: Invalid meter value '{Value}'", lineNumber, meterValueString);
            return false;
        }

        // Check if account exists
        if (!await _accountRepository.AccountExistsAsync(accountId))
        {
            AddFailureDetail(result, lineNumber, parts, "Account not found");
            _logger.LogDebug("Line {LineNumber}: Account {AccountId} not found", lineNumber, accountId);
            return false;
        }

        // Check for duplicate reading
        if (await _meterReadingRepository.MeterReadingExistsAsync(accountId, dateTime, meterReadValue))
        {
            AddFailureDetail(result, lineNumber, parts, "Duplicate reading");
            _logger.LogDebug("Line {LineNumber}: Duplicate reading for account {AccountId}", lineNumber, accountId);
            return false;
        }

        // Check if reading is not older than latest
        var latestReading = await _meterReadingRepository.GetLatestMeterReadingForAccountAsync(accountId);
        if (!MeterReadingValidator.IsNotOlderThanLatestReading(dateTime, latestReading?.MeterReadingDateTime))
        {
            AddFailureDetail(result, lineNumber, parts, "Reading is older than latest reading for this account");
            _logger.LogDebug(
                "Line {LineNumber}: Reading for account {AccountId} is older than latest reading",
                lineNumber,
                accountId);
            return false;
        }

        // All validations passed - create the reading
        try
        {
            var meterReading = new MeterReading
            {
                AccountId = accountId,
                MeterReadingDateTime = dateTime,
                MeterReadValue = meterReadValue
            };

            await _meterReadingRepository.AddMeterReadingAsync(meterReading);
            _logger.LogDebug(
                "Line {LineNumber}: Successfully added reading for account {AccountId}",
                lineNumber,
                accountId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Line {LineNumber}: Error saving reading for account {AccountId}",
                lineNumber,
                accountId);
            AddFailureDetail(result, lineNumber, parts, $"Error saving reading: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Adds failure details to the result if detail tracking is enabled
    /// </summary>
    private void AddFailureDetail(
        MeterReadingUploadResult result,
        int lineNumber,
        string[] parts,
        string reason)
    {
        if (result.FailedReadingDetails == null)
        {
            return;
        }

        result.FailedReadingDetails.Add(new FailedReadingDetail
        {
            LineNumber = lineNumber,
            AccountId = parts.Length > 0 ? parts[0] : null,
            DateTime = parts.Length > 1 ? parts[1] : null,
            MeterValue = parts.Length > 2 ? parts[2] : null,
            Reason = reason
        });
    }

    public async Task<PagedResult<MeterReadingDto>> GetMeterReadingsAsync(MeterReadingQuery query)
    {
        var (items, totalCount) = await _meterReadingRepository.GetMeterReadingsAsync(
            query.Page, 
            query.PageSize, 
            query.AccountNameFilter);

        var dtos = items.Select(mr => new MeterReadingDto
        {
            Id = mr.Id,
            AccountId = mr.AccountId,
            MeterReadingDateTime = mr.MeterReadingDateTime,
            MeterReadValue = mr.MeterReadValue,
            AccountFirstName = mr.Account.FirstName,
            AccountLastName = mr.Account.LastName
        }).ToList();

        return new PagedResult<MeterReadingDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    /// <summary>
    /// Deletes a meter reading by its ID
    /// </summary>
    /// <param name="id">The ID of the meter reading to delete</param>
    /// <returns>True if deleted successfully, false if not found</returns>
    public async Task<bool> DeleteMeterReadingAsync(int id)
    {
        _logger.LogInformation("Attempting to delete meter reading with ID {Id}", id);

        var deleted = await _meterReadingRepository.DeleteMeterReadingAsync(id);

        if (deleted)
        {
            await _meterReadingRepository.SaveChangesAsync();
            _logger.LogInformation("Successfully deleted meter reading with ID {Id}", id);
        }
        else
        {
            _logger.LogWarning("Meter reading with ID {Id} not found", id);
        }

        return deleted;
    }

}