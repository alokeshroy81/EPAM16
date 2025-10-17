using EnergyMeterReading.Application.Services;
using EnergyMeterReading.Domain.Interfaces;
using EnergyMeterReading.Infrastructure.Data;
using EnergyMeterReading.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EnergyDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IMeterReadingRepository, MeterReadingRepository>();
builder.Services.AddScoped<MeterReadingService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EnergyDbContext>();
    await context.Database.EnsureCreatedAsync();
    await SeedDatabase(context);
}

app.Run();

static async Task SeedDatabase(EnergyDbContext context)
{
    if (!await context.Accounts.AnyAsync())
    {
        var accounts = new[]
        {
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1234, FirstName = "Freya", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1239, FirstName = "Noddy", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1240, FirstName = "Archie", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1241, FirstName = "Lara", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1242, FirstName = "Tim", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1243, FirstName = "Graham", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1244, FirstName = "Tony", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1245, FirstName = "Neville", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1246, FirstName = "Jo", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1247, FirstName = "Jim", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 1248, FirstName = "Pam", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2233, FirstName = "Barry", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2344, FirstName = "Tommy", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2345, FirstName = "Jerry", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2346, FirstName = "Ollie", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2347, FirstName = "Tara", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2348, FirstName = "Tammy", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2349, FirstName = "Simon", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2350, FirstName = "Colin", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2351, FirstName = "Gladys", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2352, FirstName = "Greg", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2353, FirstName = "Tony", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2355, FirstName = "Arthur", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 2356, FirstName = "Craig", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 4534, FirstName = "JOSH", LastName = "TEST" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 6776, FirstName = "Laura", LastName = "Test" },
            new EnergyMeterReading.Domain.Entities.Account { AccountId = 8766, FirstName = "Sally", LastName = "Test" }
        };

        context.Accounts.AddRange(accounts);
        await context.SaveChangesAsync();
    }
}