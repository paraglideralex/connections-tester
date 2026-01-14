using ConnectionsTester.Models;
using ConnectionsTester.Services;
using ClosedXML.Excel;
using Xunit;

namespace ConnectionsTester.IntegrationTests;

public class ExcelIntegrationTests : IAsyncLifetime
{
    private string testExcelFile = null!;
    private string testResultsFile = null!;

    public Task InitializeAsync()
    {
        testExcelFile = Path.Combine(Path.GetTempPath(), $"test-connections-{Guid.NewGuid()}.xlsx");
        testResultsFile = Path.Combine(Path.GetTempPath(), $"test-results-{Guid.NewGuid()}.xlsx");
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        if (File.Exists(testExcelFile))
            File.Delete(testExcelFile);
        if (File.Exists(testResultsFile))
            File.Delete(testResultsFile);
        return Task.CompletedTask;
    }

    [Fact]
    public void CreateSampleFile_ShouldCreateValidExcelFile()
    {
        var writer = new ExcelWriter();
        writer.CreateSampleFile(testExcelFile);

        Assert.True(File.Exists(testExcelFile));

        using var workbook = new XLWorkbook(testExcelFile);
        var worksheet = workbook.Worksheets.First();
        
        Assert.NotNull(worksheet);
        Assert.Equal("IP Адрес", worksheet.Cell(1, 1).Value.ToString());
        Assert.Equal("Порт", worksheet.Cell(1, 2).Value.ToString());
        Assert.Equal("Имя хоста", worksheet.Cell(1, 3).Value.ToString());
        Assert.Equal("Описание", worksheet.Cell(1, 4).Value.ToString());
    }

    [Fact]
    public void ReadConnections_ShouldReadValidData()
    {
        CreateTestExcelFile(testExcelFile);
        var reader = new ExcelReader();
        var connections = reader.ReadConnections(testExcelFile);

        Assert.NotEmpty(connections);
        Assert.Contains(connections, c => c.IpAddress == "1.1.1.1" && c.Port == 443);
        Assert.Contains(connections, c => c.HostName == "github.com" && c.Port == 443);
    }

    [Fact]
    public void ReadConnections_NonExistentFile_ShouldThrowException()
    {
        var reader = new ExcelReader();
        var nonExistentFile = Path.Combine(Path.GetTempPath(), "non-existent-file.xlsx");
        Assert.Throws<FileNotFoundException>(() => reader.ReadConnections(nonExistentFile));
    }

    [Fact]
    public void WriteResults_ShouldCreateValidResultsFile()
    {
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

        writer.WriteResults(testResults, testResultsFile);

        Assert.True(File.Exists(testResultsFile));

        using var workbook = new XLWorkbook(testResultsFile);
        var worksheet = workbook.Worksheets.First();
        
        Assert.NotNull(worksheet);
        Assert.Equal("IP Адрес", worksheet.Cell(1, 1).Value.ToString());
        Assert.Equal("Статус", worksheet.Cell(1, 5).Value.ToString());
        Assert.Equal("8.8.8.8", worksheet.Cell(2, 1).Value.ToString());
        Assert.Equal("Успешно", worksheet.Cell(2, 5).Value.ToString());
        Assert.Equal("Ошибка", worksheet.Cell(3, 5).Value.ToString());
    }

    [Fact]
    public async Task FullWorkflow_ReadTestWrite_ShouldWork()
    {
        CreateTestExcelFile(testExcelFile);
        var reader = new ExcelReader();
        var tester = new ConnectionTester(5);
        var writer = new ExcelWriter();

        var options = new TestOptions
        {
            Parallel = false,
            TestHostNames = true,
            TimeoutSeconds = 10
        };

        var connections = reader.ReadConnections(testExcelFile);
        var results = await tester.TestConnectionsAsync(connections, options);
        writer.WriteResults(results, testResultsFile);

        Assert.NotEmpty(connections);
        Assert.NotEmpty(results);
        Assert.True(File.Exists(testResultsFile));
        Assert.Equal(connections.Count, results.Count);
    }

    private void CreateTestExcelFile(string filePath)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Соединения");

        worksheet.Cell(1, 1).Value = "IP Адрес";
        worksheet.Cell(1, 2).Value = "Порт";
        worksheet.Cell(1, 3).Value = "Имя хоста";
        worksheet.Cell(1, 4).Value = "Описание";

        worksheet.Cell(2, 1).Value = "1.1.1.1";
        worksheet.Cell(2, 2).Value = 443;
        worksheet.Cell(2, 3).Value = "";
        worksheet.Cell(2, 4).Value = "Cloudflare";

        worksheet.Cell(3, 1).Value = "";
        worksheet.Cell(3, 2).Value = 443;
        worksheet.Cell(3, 3).Value = "github.com";
        worksheet.Cell(3, 4).Value = "GitHub";

        worksheet.Cell(4, 1).Value = "";
        worksheet.Cell(4, 2).Value = 443;
        worksheet.Cell(4, 3).Value = "microsoft.com";
        worksheet.Cell(4, 4).Value = "Microsoft";

        workbook.SaveAs(filePath);
    }
}
