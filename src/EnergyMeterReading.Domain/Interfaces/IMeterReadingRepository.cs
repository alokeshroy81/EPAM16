using EnergyMeterReading.Domain.Entities;

namespace EnergyMeterReading.Domain.Interfaces;

public interface IMeterReadingRepository
{
    Task<bool> MeterReadingExistsAsync(int accountId, DateTime dateTime, int readValue);
    Task AddMeterReadingAsync(MeterReading meterReading);
    Task<MeterReading?> GetMeterReadingByIdAsync(int id);
    Task<MeterReading?> GetLatestMeterReadingForAccountAsync(int accountId);
    Task<(IEnumerable<MeterReading> Items, int TotalCount)> GetMeterReadingsAsync(int page, int pageSize, string? accountNameFilter = null);
    Task<bool> DeleteMeterReadingAsync(int id);
    Task SaveChangesAsync();
}