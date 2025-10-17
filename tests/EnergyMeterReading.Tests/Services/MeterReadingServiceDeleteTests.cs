using EnergyMeterReading.Application.Services;
using EnergyMeterReading.Domain.Entities;
using EnergyMeterReading.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EnergyMeterReading.Tests.Services;

public class MeterReadingServiceDeleteTests
{
    private readonly Mock<IMeterReadingRepository> _mockMeterReadingRepository;
    private readonly Mock<IAccountRepository> _mockAccountRepository;
    private readonly Mock<ILogger<MeterReadingService>> _mockLogger;
    private readonly MeterReadingService _service;

    public MeterReadingServiceDeleteTests()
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
    public async Task DeleteMeterReadingAsync_ExistingId_ReturnsTrue()
    {
        // Arrange
        int meterReadingId = 1;
        _mockMeterReadingRepository
            .Setup(x => x.DeleteMeterReadingAsync(meterReadingId))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteMeterReadingAsync(meterReadingId);

        // Assert
        Assert.True(result);
        _mockMeterReadingRepository.Verify(x => x.DeleteMeterReadingAsync(meterReadingId), Times.Once);
        _mockMeterReadingRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteMeterReadingAsync_NonExistingId_ReturnsFalse()
    {
        // Arrange
        int meterReadingId = 999;
        _mockMeterReadingRepository
            .Setup(x => x.DeleteMeterReadingAsync(meterReadingId))
            .ReturnsAsync(false);

        // Act
        var result = await _service.DeleteMeterReadingAsync(meterReadingId);

        // Assert
        Assert.False(result);
        _mockMeterReadingRepository.Verify(x => x.DeleteMeterReadingAsync(meterReadingId), Times.Once);
        _mockMeterReadingRepository.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(9999)]
    public async Task DeleteMeterReadingAsync_VariousIds_CallsRepositoryCorrectly(int id)
    {
        // Arrange
        _mockMeterReadingRepository
            .Setup(x => x.DeleteMeterReadingAsync(id))
            .ReturnsAsync(true);

        // Act
        await _service.DeleteMeterReadingAsync(id);

        // Assert
        _mockMeterReadingRepository.Verify(x => x.DeleteMeterReadingAsync(id), Times.Once);
    }
}
