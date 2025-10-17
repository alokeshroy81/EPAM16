using System.Text;
using EnergyMeterReading.Application.Services;
using EnergyMeterReading.Domain.Entities;
using EnergyMeterReading.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EnergyMeterReading.Tests.Services;

public class MeterReadingServiceTests
{
    private readonly Mock<IMeterReadingRepository> _mockMeterReadingRepository;
    private readonly Mock<IAccountRepository> _mockAccountRepository;
    private readonly Mock<ILogger<MeterReadingService>> _mockLogger;
    private readonly MeterReadingService _service;

    public MeterReadingServiceTests()
    {
        _mockMeterReadingRepository = new Mock<IMeterReadingRepository>();
        _mockAccountRepository = new Mock<IAccountRepository>();
        _mockLogger = new Mock<ILogger<MeterReadingService>>();
        _service = new MeterReadingService(
            _mockMeterReadingRepository.Object,
            _mockAccountRepository.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task ProcessMeterReadingCsvAsync_ValidData_ReturnsCorrectResult()
    {
        var csvContent = "AccountId,MeterReadingDateTime,MeterReadValue\n1234,22/04/2019 09:24,1002";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        _mockAccountRepository.Setup(x => x.AccountExistsAsync(1234)).ReturnsAsync(true);
        _mockMeterReadingRepository.Setup(x => x.MeterReadingExistsAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<int>())).ReturnsAsync(false);
        _mockMeterReadingRepository.Setup(x => x.GetLatestMeterReadingForAccountAsync(It.IsAny<int>())).ReturnsAsync((MeterReading?)null);

        var result = await _service.ProcessMeterReadingCsvAsync(stream);

        Assert.Equal(1, result.SuccessfulReadings);
        Assert.Equal(0, result.FailedReadings);
        _mockMeterReadingRepository.Verify(x => x.AddMeterReadingAsync(It.IsAny<MeterReading>()), Times.Once);
    }

    [Fact]
    public async Task ProcessMeterReadingCsvAsync_InvalidAccount_ReturnsFailedResult()
    {
        var csvContent = "AccountId,MeterReadingDateTime,MeterReadValue\n9999,22/04/2019 09:24,1002";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        _mockAccountRepository.Setup(x => x.AccountExistsAsync(9999)).ReturnsAsync(false);

        var result = await _service.ProcessMeterReadingCsvAsync(stream);

        Assert.Equal(0, result.SuccessfulReadings);
        Assert.Equal(1, result.FailedReadings);
        _mockMeterReadingRepository.Verify(x => x.AddMeterReadingAsync(It.IsAny<MeterReading>()), Times.Never);
    }

    [Fact]
    public async Task ProcessMeterReadingCsvAsync_DuplicateReading_ReturnsFailedResult()
    {
        var csvContent = "AccountId,MeterReadingDateTime,MeterReadValue\n1234,22/04/2019 09:24,1002";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        _mockAccountRepository.Setup(x => x.AccountExistsAsync(1234)).ReturnsAsync(true);
        _mockMeterReadingRepository.Setup(x => x.MeterReadingExistsAsync(1234, It.IsAny<DateTime>(), 1002)).ReturnsAsync(true);

        var result = await _service.ProcessMeterReadingCsvAsync(stream);

        Assert.Equal(0, result.SuccessfulReadings);
        Assert.Equal(1, result.FailedReadings);
        _mockMeterReadingRepository.Verify(x => x.AddMeterReadingAsync(It.IsAny<MeterReading>()), Times.Never);
    }

    [Fact]
    public async Task ProcessMeterReadingCsvAsync_InvalidMeterReadValue_ReturnsFailedResult()
    {
        var csvContent = "AccountId,MeterReadingDateTime,MeterReadValue\n1234,22/04/2019 09:24,VOID";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        _mockAccountRepository.Setup(x => x.AccountExistsAsync(1234)).ReturnsAsync(true);

        var result = await _service.ProcessMeterReadingCsvAsync(stream);

        Assert.Equal(0, result.SuccessfulReadings);
        Assert.Equal(1, result.FailedReadings);
        _mockMeterReadingRepository.Verify(x => x.AddMeterReadingAsync(It.IsAny<MeterReading>()), Times.Never);
    }
}