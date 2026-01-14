using ConnectionsTester.Models;
using ConnectionsTester.Services;
using OfficeOpenXml;
using Xunit;

namespace ConnectionsTester.IntegrationTests;

/// <summary>
/// Интеграционные тесты для работы с Excel файлами
/// </summary>
public class ExcelIntegrationTests : IAsyncLifetime
{
    private string _testExcelFile = null!;
    private string _testResultsFile = null!;

    public Task InitializeAsync()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        
        _testExcelFile = Path.Combine(Path.GetTempPath(), $"test-connections-{Guid.NewGuid()}.xlsx");
        _testResultsFile = Path.Combine(Path.GetTempPath(), $"test-results-{Guid.NewGuid()}.xlsx");
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        if (File.Exists(_testExcelFile))
            File.Delete(_testExcelFile);
        if (File.Exists(_testResultsFile))
            File.Delete(_testResultsFile);
        return Task.CompletedTask;
    }

    [Fact]
    public void CreateSampleFile_ShouldCreateValidExcelFile()
    {
        // Arrange
        var writer = new ExcelWriter();

        // Act
        writer.CreateSampleFile(_testExcelFile);

        // Assert
        Assert.True(File.Exists(_testExcelFile));

        // Проверяем содержимое файла
        using var package = new ExcelPackage(new FileInfo(_testExcelFile));
        var worksheet = package.Workbook.Worksheets.First();
        
        Assert.NotNull(worksheet);
        Assert.Equal("IP Адрес", worksheet.Cells[1, 1].Value?.ToString());
        Assert.Equal("Порт", worksheet.Cells[1, 2].Value?.ToString());
        Assert.Equal("Имя хоста", worksheet.Cells[1, 3].Value?.ToString());
        Assert.Equal("Описание", worksheet.Cells[1, 4].Value?.ToString());
    }

    [Fact]
    public void ReadConnections_ShouldReadValidData()
    {
        // Arrange
        CreateTestExcelFile(_testExcelFile);
        var reader = new ExcelReader();

        // Act
        var connections = reader.ReadConnections(_testExcelFile);

        // Assert
        Assert.NotEmpty(connections);
        Assert.Contains(connections, c => c.IpAddress == "1.1.1.1" && c.Port == 443);
        Assert.Contains(connections, c => c.HostName == "github.com" && c.Port == 443);
    }

    [Fact]
    public void ReadConnections_NonExistentFile_ShouldThrowException()
    {
        // Arrange
        var reader = new ExcelReader();
        var nonExistentFile = Path.Combine(Path.GetTempPath(), "non-existent-file.xlsx");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => reader.ReadConnections(nonExistentFile));
    }

    [Fact]
    public void WriteResults_ShouldCreateValidResultsFile()
    {
        // Arrange
        var writer = new ExcelWriter();
        var testResults = new List<TestResult>
        {
            new()
            {
                Connection = new ConnectionInfo { IpAddress = "8.8.8.8", Port = 53, Description = "Google DNS" },
                Success = true,
                ResponseTimeMs = 15,
                TestTime = DateTime.Now
            },
            new()
            {
                Connection = new ConnectionInfo { HostName = "invalid.local", Port = 80, Description = "Invalid" },
                Success = false,
                ErrorMessage = "Connection failed",
                TestTime = DateTime.Now
            }
        };

        // Act
        writer.WriteResults(testResults, _testResultsFile);

        // Assert
        Assert.True(File.Exists(_testResultsFile));

        // Проверяем содержимое
        using var package = new ExcelPackage(new FileInfo(_testResultsFile));
        var worksheet = package.Workbook.Worksheets.First();
        
        Assert.NotNull(worksheet);
        
        // Проверяем заголовки
        Assert.Equal("IP Адрес", worksheet.Cells[1, 1].Value?.ToString());
        Assert.Equal("Статус", worksheet.Cells[1, 5].Value?.ToString());
        
        // Проверяем данные
        Assert.Equal("8.8.8.8", worksheet.Cells[2, 1].Value?.ToString());
        Assert.Equal("Успешно", worksheet.Cells[2, 5].Value?.ToString());
        Assert.Equal("Ошибка", worksheet.Cells[3, 5].Value?.ToString());
    }

    [Fact]
    public async Task FullWorkflow_ReadTestWrite_ShouldWork()
    {
        // Arrange
        CreateTestExcelFile(_testExcelFile);
        var reader = new ExcelReader();
        var tester = new ConnectionTester(5);
        var writer = new ExcelWriter();

        var options = new TestOptions
        {
            Parallel = false,
            TestHostNames = true,  // Включаем тестирование по hostname, так как не все записи имеют IP
            TimeoutSeconds = 10
        };

        // Act
        var connections = reader.ReadConnections(_testExcelFile);
        var results = await tester.TestConnectionsAsync(connections, options);
        writer.WriteResults(results, _testResultsFile);

        // Assert
        Assert.NotEmpty(connections);
        Assert.NotEmpty(results);
        Assert.True(File.Exists(_testResultsFile));
        
        // Проверяем, что количество результатов соответствует количеству соединений
        Assert.Equal(connections.Count, results.Count);
    }

    private void CreateTestExcelFile(string filePath)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Соединения");

        // Заголовки
        worksheet.Cells[1, 1].Value = "IP Адрес";
        worksheet.Cells[1, 2].Value = "Порт";
        worksheet.Cells[1, 3].Value = "Имя хоста";
        worksheet.Cells[1, 4].Value = "Описание";

        // Тестовые данные (используем только HTTPS порт 443, чтобы избежать проблем с правами доступа)
        worksheet.Cells[2, 1].Value = "1.1.1.1";
        worksheet.Cells[2, 2].Value = 443;
        worksheet.Cells[2, 3].Value = "";
        worksheet.Cells[2, 4].Value = "Cloudflare";

        worksheet.Cells[3, 1].Value = "";
        worksheet.Cells[3, 2].Value = 443;
        worksheet.Cells[3, 3].Value = "github.com";
        worksheet.Cells[3, 4].Value = "GitHub";

        worksheet.Cells[4, 1].Value = "";
        worksheet.Cells[4, 2].Value = 443;
        worksheet.Cells[4, 3].Value = "microsoft.com";
        worksheet.Cells[4, 4].Value = "Microsoft";

        package.SaveAs(new FileInfo(filePath));
    }
}
