namespace EnergyMeterReading.Application.DTOs;

public class MeterReadingQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? AccountNameFilter { get; set; }
}