using EnergyMeterReading.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnergyMeterReading.Infrastructure.Data;

public class EnergyDbContext : DbContext
{
    public EnergyDbContext(DbContextOptions<EnergyDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<MeterReading> MeterReadings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountId);
            entity.Property(e => e.AccountId).ValueGeneratedNever();
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<MeterReading>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.AccountId).IsRequired();
            entity.Property(e => e.MeterReadingDateTime).IsRequired();
            entity.Property(e => e.MeterReadValue).IsRequired();

            entity.HasOne(e => e.Account)
                  .WithMany(a => a.MeterReadings)
                  .HasForeignKey(e => e.AccountId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.AccountId, e.MeterReadingDateTime, e.MeterReadValue })
                  .IsUnique();
        });

        base.OnModelCreating(modelBuilder);
    }
}