using EnergyMeterReading.Application.DTOs;
using EnergyMeterReading.Application.Services;
using EnergyMeterReading.Domain.Constants;
using Microsoft.AspNetCore.Mvc;

namespace EnergyMeterReading.WebApi.Controllers;

/// <summary>
/// API Controller for managing meter readings
/// </summary>
[ApiController]
[Route("api/meter-reading")]
[Produces("application/json")]
public class MeterReadingController : ControllerBase
{
    private readonly MeterReadingService _meterReadingService;
    private readonly ILogger<MeterReadingController> _logger;

    public MeterReadingController(
        MeterReadingService meterReadingService,
        ILogger<MeterReadingController> logger)
    {
        _meterReadingService = meterReadingService;
        _logger = logger;
    }

    /// <summary>
    /// Upload and process a CSV file containing meter readings
    /// </summary>
    /// <param name="file">The CSV file to upload</param>
    /// <param name="includeDetails">Whether to include detailed failure information</param>
    /// <returns>Result containing success/failure counts</returns>
    /// <response code="200">Successfully processed the file</response>
    /// <response code="400">Invalid file or file format</response>
    /// <response code="413">File too large</response>
    /// <response code="500">Server error during processing</response>
    [HttpPost("meter-reading-uploads")]
    [ProducesResponseType(typeof(MeterReadingUploadResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UploadMeterReadings(
        IFormFile file,
        [FromQuery] bool includeDetails = false)
    {
        _logger.LogInformation("Received meter reading upload request. File: {FileName}, Size: {FileSize}",
            file?.FileName, file?.Length);

        // Validate file exists
        if (file == null || file.Length == 0)
        {
            _logger.LogWarning("Upload rejected: No file provided");
            return BadRequest(new ProblemDetails
            {
                Title = "No file uploaded",
                Detail = "Please select a CSV file to upload",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // Validate file size
        if (file.Length > MeterReadingConstants.MaxUploadFileSizeBytes)
        {
            _logger.LogWarning("Upload rejected: File too large ({FileSize} bytes)", file.Length);
            return StatusCode(StatusCodes.Status413PayloadTooLarge, new ProblemDetails
            {
                Title = "File too large",
                Detail = $"Maximum file size is {MeterReadingConstants.MaxUploadFileSizeBytes / (1024 * 1024)} MB",
                Status = StatusCodes.Status413PayloadTooLarge
            });
        }

        // Validate file extension
        if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Upload rejected: Invalid file type '{FileName}'", file.FileName);
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid file type",
                Detail = "Only CSV files are accepted",
                Status = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            using var stream = file.OpenReadStream();
            var result = await _meterReadingService.ProcessMeterReadingCsvAsync(stream, includeDetails);

            _logger.LogInformation(
                "Upload completed. Successful: {Successful}, Failed: {Failed}",
                result.SuccessfulReadings,
                result.FailedReadings);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Invalid operation during CSV processing");
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid CSV format",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error processing meter reading upload");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Server error",
                Detail = "An unexpected error occurred while processing the file",
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Retrieve paginated meter readings with optional filtering
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page (max 100)</param>
    /// <param name="accountNameFilter">Optional filter by account first or last name</param>
    /// <returns>Paginated list of meter readings</returns>
    /// <response code="200">Successfully retrieved meter readings</response>
    /// <response code="400">Invalid query parameters</response>
    /// <response code="500">Server error during retrieval</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MeterReadingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMeterReadings(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? accountNameFilter = null)
    {
        // Validate pagination parameters
        if (page < 1)
        {
            _logger.LogWarning("Invalid page number: {Page}", page);
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid page number",
                Detail = "Page number must be greater than 0",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (pageSize < 1 || pageSize > 100)
        {
            _logger.LogWarning("Invalid page size: {PageSize}", pageSize);
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid page size",
                Detail = "Page size must be between 1 and 100",
                Status = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            var query = new MeterReadingQuery
            {
                Page = page,
                PageSize = pageSize,
                AccountNameFilter = accountNameFilter
            };

            _logger.LogDebug(
                "Fetching meter readings: Page={Page}, PageSize={PageSize}, Filter={Filter}",
                page, pageSize, accountNameFilter);

            var result = await _meterReadingService.GetMeterReadingsAsync(query);

            _logger.LogDebug("Retrieved {Count} meter readings", result.Items.Count());

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving meter readings");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Server error",
                Detail = "An unexpected error occurred while retrieving meter readings",
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Delete a meter reading by its ID
    /// </summary>
    /// <param name="id">The ID of the meter reading to delete</param>
    /// <returns>No content if deleted successfully</returns>
    /// <response code="204">Successfully deleted the meter reading</response>
    /// <response code="404">Meter reading not found</response>
    /// <response code="500">Server error during deletion</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteMeterReading(int id)
    {
        _logger.LogInformation("Received request to delete meter reading with ID {Id}", id);

        // Validate ID
        if (id <= 0)
        {
            _logger.LogWarning("Invalid meter reading ID: {Id}", id);
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid ID",
                Detail = "Meter reading ID must be greater than 0",
                Status = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            var deleted = await _meterReadingService.DeleteMeterReadingAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("Meter reading with ID {Id} not found", id);
                return NotFound(new ProblemDetails
                {
                    Title = "Meter reading not found",
                    Detail = $"No meter reading exists with ID {id}",
                    Status = StatusCodes.Status404NotFound
                });
            }

            _logger.LogInformation("Successfully deleted meter reading with ID {Id}", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting meter reading with ID {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Server error",
                Detail = "An unexpected error occurred while deleting the meter reading",
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }
}