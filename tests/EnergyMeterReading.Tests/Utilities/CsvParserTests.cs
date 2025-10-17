using EnergyMeterReading.Application.Utilities;
using Xunit;

namespace EnergyMeterReading.Tests.Utilities;

public class CsvParserTests
{
    [Theory]
    [InlineData("AccountId,MeterReadingDateTime,MeterReadValue", ',')]
    [InlineData("AccountId;MeterReadingDateTime;MeterReadValue", ';')]
    [InlineData("AccountId\tMeterReadingDateTime\tMeterReadValue", '\t')]
    [InlineData("AccountId|MeterReadingDateTime|MeterReadValue", '|')]
    [InlineData("AccountId:MeterReadingDateTime:MeterReadValue", ':')]
    public void DetectSeparator_WithDifferentSeparators_ReturnsCorrectSeparator(string headerLine, char expectedSeparator)
    {
        // Act
        var separator = CsvParser.DetectSeparator(headerLine);

        // Assert
        Assert.Equal(expectedSeparator, separator);
    }

    [Fact]
    public void ParseLine_WithCommas_ReturnsCorrectFields()
    {
        // Arrange
        var line = "1234,22/04/2019 09:24,1002";

        // Act
        var fields = CsvParser.ParseLine(line, ',');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("22/04/2019 09:24", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithSemicolons_ReturnsCorrectFields()
    {
        // Arrange
        var line = "1234;22/04/2019 09:24;1002";

        // Act
        var fields = CsvParser.ParseLine(line, ';');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("22/04/2019 09:24", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithTabs_ReturnsCorrectFields()
    {
        // Arrange
        var line = "1234\t22/04/2019 09:24\t1002";

        // Act
        var fields = CsvParser.ParseLine(line, '\t');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("22/04/2019 09:24", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithPipes_ReturnsCorrectFields()
    {
        // Arrange
        var line = "1234|22/04/2019 09:24|1002";

        // Act
        var fields = CsvParser.ParseLine(line, '|');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("22/04/2019 09:24", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithQuotedFields_ReturnsCorrectFields()
    {
        // Arrange
        var line = "\"1234\",\"22/04/2019 09:24\",\"1002\"";

        // Act
        var fields = CsvParser.ParseLine(line, ',');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("22/04/2019 09:24", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithQuotedFieldContainingComma_ReturnsCorrectFields()
    {
        // Arrange
        var line = "1234,\"Account Name, Inc\",1002";

        // Act
        var fields = CsvParser.ParseLine(line, ',');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("Account Name, Inc", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithEscapedQuotes_ReturnsCorrectFields()
    {
        // Arrange
        var line = "1234,\"Test \"\"quoted\"\" value\",1002";

        // Act
        var fields = CsvParser.ParseLine(line, ',');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("Test \"quoted\" value", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithMixedQuotedAndUnquoted_ReturnsCorrectFields()
    {
        // Arrange
        var line = "1234,\"22/04/2019 09:24\",1002";

        // Act
        var fields = CsvParser.ParseLine(line, ',');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("22/04/2019 09:24", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_WithWhitespace_TrimsCorrectly()
    {
        // Arrange
        var line = " 1234 , 22/04/2019 09:24 , 1002 ";

        // Act
        var fields = CsvParser.ParseLine(line, ',');

        // Assert
        Assert.Equal(3, fields.Length);
        Assert.Equal("1234", fields[0]);
        Assert.Equal("22/04/2019 09:24", fields[1]);
        Assert.Equal("1002", fields[2]);
    }

    [Fact]
    public void ParseLine_EmptyLine_ReturnsEmptyArray()
    {
        // Arrange
        var line = "";

        // Act
        var fields = CsvParser.ParseLine(line, ',');

        // Assert
        Assert.Empty(fields);
    }

    [Fact]
    public void ValidateFieldCount_WithCorrectCount_ReturnsTrue()
    {
        // Arrange
        var fields = new[] { "1234", "22/04/2019 09:24", "1002" };

        // Act
        var isValid = CsvParser.ValidateFieldCount(fields, 3);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void ValidateFieldCount_WithInsufficientCount_ReturnsFalse()
    {
        // Arrange
        var fields = new[] { "1234", "22/04/2019 09:24" };

        // Act
        var isValid = CsvParser.ValidateFieldCount(fields, 3);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void ValidateFieldCount_WithExtraFields_ReturnsTrue()
    {
        // Arrange - Extra fields are allowed
        var fields = new[] { "1234", "22/04/2019 09:24", "1002", "extra" };

        // Act
        var isValid = CsvParser.ValidateFieldCount(fields, 3);

        // Assert
        Assert.True(isValid);
    }
}
