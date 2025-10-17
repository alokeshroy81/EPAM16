namespace EnergyMeterReading.Application.DTOs;

public class MeterReadingDto
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public DateTime MeterReadingDateTime { get; set; }
    public int MeterReadValue { get; set; }
    public string AccountFirstName { get; set; } = string.Empty;
    public string AccountLastName { get; set; } = string.Empty;
    public string AccountFullName => $"{AccountFirstName} {AccountLastName}";
}