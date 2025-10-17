using EnergyMeterReading.Domain.Entities;
using EnergyMeterReading.Domain.Interfaces;
using EnergyMeterReading.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyMeterReading.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly EnergyDbContext _context;

    public AccountRepository(EnergyDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetAccountByIdAsync(int accountId)
    {
        return await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
    }

    public async Task<bool> AccountExistsAsync(int accountId)
    {
        return await _context.Accounts.AnyAsync(a => a.AccountId == accountId);
    }
}