using EnergyMeterReading.Domain.Entities;

namespace EnergyMeterReading.Domain.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetAccountByIdAsync(int accountId);
    Task<bool> AccountExistsAsync(int accountId);
}