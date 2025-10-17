using EnergyMeterReading.Domain.Entities;
using EnergyMeterReading.Domain.Interfaces;
using EnergyMeterReading.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyMeterReading.Infrastructure.Repositories;

public class MeterReadingRepository : IMeterReadingRepository
{
    private readonly EnergyDbContext _context;

    public MeterReadingRepository(EnergyDbContext context)
    {
        _context = context;
    }

    public async Task<bool> MeterReadingExistsAsync(int accountId, DateTime dateTime, int readValue)
    {
        return await _context.MeterReadings
            .AnyAsync(mr => mr.AccountId == accountId && 
                           mr.MeterReadingDateTime == dateTime && 
                           mr.MeterReadValue == readValue);
    }

    public async Task AddMeterReadingAsync(MeterReading meterReading)
    {
        await _context.MeterReadings.AddAsync(meterReading);
    }

    public async Task<MeterReading?> GetMeterReadingByIdAsync(int id)
    {
        return await _context.MeterReadings
            .Include(mr => mr.Account)
            .FirstOrDefaultAsync(mr => mr.Id == id);
    }

    public async Task<MeterReading?> GetLatestMeterReadingForAccountAsync(int accountId)
    {
        return await _context.MeterReadings
            .Where(mr => mr.AccountId == accountId)
            .OrderByDescending(mr => mr.MeterReadingDateTime)
            .FirstOrDefaultAsync();
    }

    public async Task<(IEnumerable<MeterReading> Items, int TotalCount)> GetMeterReadingsAsync(int page, int pageSize, string? accountNameFilter = null)
    {
        var query = _context.MeterReadings.Include(mr => mr.Account).AsQueryable();

        if (!string.IsNullOrWhiteSpace(accountNameFilter))
        {
            query = query.Where(mr => 
                mr.Account.FirstName.Contains(accountNameFilter) || 
                mr.Account.LastName.Contains(accountNameFilter));
        }

        var totalCount = await query.CountAsync();
        
        var items = await query
            .OrderByDescending(mr => mr.MeterReadingDateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<bool> DeleteMeterReadingAsync(int id)
    {
        var meterReading = await _context.MeterReadings.FindAsync(id);

        if (meterReading == null)
            return false;

        _context.MeterReadings.Remove(meterReading);
        return true;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}