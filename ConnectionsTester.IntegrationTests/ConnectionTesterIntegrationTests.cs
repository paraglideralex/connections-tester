using ConnectionsTester.Models;
using ConnectionsTester.Services;
using Xunit;

namespace ConnectionsTester.IntegrationTests;

/// <summary>
/// Интеграционные тесты для проверки работы с реальными сетевыми соединениями
/// </summary>
public class ConnectionTesterIntegrationTests : IAsyncLifetime
{
    private string _testExcelFile = null!;
    private string _testResultsFile = null!;

    public Task InitializeAsync()
    {
        // Создаем уникальные имена файлов для каждого теста
        _testExcelFile = Path.Combine(Path.GetTempPath(), $"test-connections-{Guid.NewGuid()}.xlsx");
        _testResultsFile = Path.Combine(Path.GetTempPath(), $"test-results-{Guid.NewGuid()}.xlsx");
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        // Очищаем тестовые файлы
        if (File.Exists(_testExcelFile))
            File.Delete(_testExcelFile);
        if (File.Exists(_testResultsFile))
            File.Delete(_testResultsFile);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task TestKnownPublicServers_Parallel_Success()
    {
        // Arrange
        var connections = new List<ConnectionInfo>
        {
            new() { IpAddress = "8.8.8.8", Port = 53, HostName = "dns.google", Description = "Google DNS" },
            new() { IpAddress = "1.1.1.1", Port = 443, HostName = "one.one.one.one", Description = "Cloudflare DNS" },
            new() { HostName = "github.com", Port = 443, Description = "GitHub" },
            new() { HostName = "microsoft.com", Port = 443, Description = "Microsoft" }
        };

        var options = new TestOptions
        {
            Parallel = true,
            TestHostNames = true,
            TimeoutSeconds = 10
        };

        var tester = new ConnectionTester(options.TimeoutSeconds);

        // Act
        var results = await tester.TestConnectionsAsync(connections, options);

        // Assert
        Assert.NotEmpty(results);
        
        // Проверяем, что хотя бы некоторые соединения успешны
        var successfulResults = results.Where(r => r.Success).ToList();
        Assert.NotEmpty(successfulResults);

        // Проверяем, что у успешных соединений есть время отклика
        foreach (var result in successfulResults)
        {
            Assert.True(result.ResponseTimeMs > 0, $"Время отклика должно быть больше 0 для {result.Connection}");
            Assert.True(result.ResponseTimeMs < options.TimeoutSeconds * 1000, 
                $"Время отклика {result.ResponseTimeMs}ms не должно превышать таймаут");
        }
    }

    [Fact]
    public async Task TestKnownPublicServers_Sequential_Success()
    {
        // Arrange
        var connections = new List<ConnectionInfo>
        {
            new() { IpAddress = "8.8.8.8", Port = 53, Description = "Google DNS" },
            new() { IpAddress = "1.1.1.1", Port = 443, Description = "Cloudflare" }
        };

        var options = new TestOptions
        {
            Parallel = false,
            TestHostNames = false,
            TimeoutSeconds = 10
        };

        var tester = new ConnectionTester(options.TimeoutSeconds);

        // Act
        var results = await tester.TestConnectionsAsync(connections, options);

        // Assert
        Assert.Equal(2, results.Count);
        
        // Проверяем, что результаты упорядочены по времени
        for (int i = 1; i < results.Count; i++)
        {
            Assert.True(results[i].TestTime >= results[i - 1].TestTime,
                "В последовательном режиме тесты должны выполняться по порядку");
        }
    }

    [Fact]
    public async Task TestInvalidConnection_ShouldFail()
    {
        // Arrange
        var connections = new List<ConnectionInfo>
        {
            new() { IpAddress = "192.0.2.1", Port = 12345, Description = "Несуществующий сервер" }
        };

        var options = new TestOptions
        {
            Parallel = false,
            TestHostNames = false,
            TimeoutSeconds = 3
        };

        var tester = new ConnectionTester(options.TimeoutSeconds);

        // Act
        var results = await tester.TestConnectionsAsync(connections, options);

        // Assert
        Assert.Single(results);
        Assert.False(results[0].Success);
        Assert.NotNull(results[0].ErrorMessage);
    }

    [Fact]
    public async Task TestWithHostName_WhenEnabled_ShouldTestBothIpAndHostname()
    {
        // Arrange
        var connections = new List<ConnectionInfo>
        {
            new() { IpAddress = "8.8.8.8", Port = 53, HostName = "dns.google", Description = "Google DNS" }
        };

        var options = new TestOptions
        {
            Parallel = false,
            TestHostNames = true,
            TimeoutSeconds = 10
        };

        var tester = new ConnectionTester(options.TimeoutSeconds);

        // Act
        var results = await tester.TestConnectionsAsync(connections, options);

        // Assert
        // Должно быть 2 результата: один для IP, один для hostname
        Assert.Equal(2, results.Count);
        Assert.Contains(results, r => !string.IsNullOrEmpty(r.Connection.IpAddress) && r.Connection.IpAddress == "8.8.8.8");
        Assert.Contains(results, r => !string.IsNullOrEmpty(r.Connection.HostName) && r.Connection.HostName == "dns.google");
    }

    [Fact]
    public async Task TestWithHostName_WhenDisabled_ShouldTestOnlyIp()
    {
        // Arrange
        var connections = new List<ConnectionInfo>
        {
            new() { IpAddress = "8.8.8.8", Port = 53, HostName = "dns.google", Description = "Google DNS" }
        };

        var options = new TestOptions
        {
            Parallel = false,
            TestHostNames = false,
            TimeoutSeconds = 10
        };

        var tester = new ConnectionTester(options.TimeoutSeconds);

        // Act
        var results = await tester.TestConnectionsAsync(connections, options);

        // Assert
        // Должен быть 1 результат только для IP
        Assert.Single(results);
        Assert.Equal("8.8.8.8", results[0].Connection.IpAddress);
    }
}
