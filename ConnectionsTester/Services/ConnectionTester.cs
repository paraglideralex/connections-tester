using System.Diagnostics;
using System.Net.Sockets;
using ConnectionsTester.Models;

namespace ConnectionsTester.Services;

/// <summary>
/// Сервис для тестирования соединений
/// </summary>
public class ConnectionTester
{
    private readonly int _timeoutMs;

    public ConnectionTester(int timeoutSeconds = 5)
    {
        _timeoutMs = timeoutSeconds * 1000;
    }

    /// <summary>
    /// Тестирует список соединений
    /// </summary>
    /// <param name="connections">Список соединений для тестирования</param>
    /// <param name="options">Опции тестирования</param>
    /// <returns>Список результатов тестирования</returns>
    public async Task<List<TestResult>> TestConnectionsAsync(
        List<ConnectionInfo> connections, 
        TestOptions options)
    {
        Console.WriteLine($"\n{'=',-60}");
        Console.WriteLine($"Начинаем тестирование {connections.Count} соединений");
        Console.WriteLine($"Режим: {(options.Parallel ? "Параллельный" : "Последовательный")}");
        Console.WriteLine($"Таймаут: {options.TimeoutSeconds} сек");
        Console.WriteLine($"{'=',-60}\n");

        var results = new List<TestResult>();

        if (options.Parallel)
        {
            // Параллельное выполнение
            var tasks = connections.SelectMany(conn => GetTestTasks(conn, options))
                                  .ToList();
            
            var testResults = await Task.WhenAll(tasks);
            results.AddRange(testResults);
        }
        else
        {
            // Последовательное выполнение
            foreach (var connection in connections)
            {
                var testTasks = GetTestTasks(connection, options);
                foreach (var task in testTasks)
                {
                    var result = await task;
                    results.Add(result);
                    Console.WriteLine(result);
                }
            }
        }

        // Выводим результаты в параллельном режиме после завершения
        if (options.Parallel)
        {
            foreach (var result in results.OrderBy(r => r.TestTime))
            {
                Console.WriteLine(result);
            }
        }

        PrintSummary(results);

        return results;
    }

    /// <summary>
    /// Получает список задач для тестирования одного соединения
    /// </summary>
    private IEnumerable<Task<TestResult>> GetTestTasks(ConnectionInfo connection, TestOptions options)
    {
        // Тестируем по IP адресу
        if (!string.IsNullOrEmpty(connection.IpAddress))
        {
            yield return TestSingleConnectionAsync(
                connection.IpAddress, 
                connection.Port, 
                connection, 
                "IP");
        }

        // Тестируем по имени хоста, если опция включена
        if (options.TestHostNames && !string.IsNullOrEmpty(connection.HostName))
        {
            yield return TestSingleConnectionAsync(
                connection.HostName, 
                connection.Port, 
                connection, 
                "Host");
        }
    }

    /// <summary>
    /// Тестирует одно соединение
    /// </summary>
    private async Task<TestResult> TestSingleConnectionAsync(
        string address, 
        int port, 
        ConnectionInfo originalConnection, 
        string addressType)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new TestResult
        {
            Connection = new ConnectionInfo
            {
                IpAddress = addressType == "IP" ? address : originalConnection.IpAddress,
                HostName = addressType == "Host" ? address : originalConnection.HostName,
                Port = port,
                Description = originalConnection.Description
            },
            TestTime = DateTime.Now
        };

        try
        {
            using var client = new TcpClient();
            var connectTask = client.ConnectAsync(address, port);
            var timeoutTask = Task.Delay(_timeoutMs);

            var completedTask = await Task.WhenAny(connectTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                result.Success = false;
                result.ErrorMessage = "Таймаут";
            }
            else if (connectTask.IsFaulted)
            {
                result.Success = false;
                result.ErrorMessage = connectTask.Exception?.InnerException?.Message ?? "Неизвестная ошибка";
            }
            else
            {
                result.Success = true;
                result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
        }
        finally
        {
            stopwatch.Stop();
            if (!result.Success && result.ResponseTimeMs == 0)
            {
                result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
            }
        }

        return result;
    }

    /// <summary>
    /// Выводит сводную информацию о тестировании
    /// </summary>
    private void PrintSummary(List<TestResult> results)
    {
        Console.WriteLine($"\n{'=',-60}");
        Console.WriteLine("Сводка");
        Console.WriteLine($"{'=',-60}");
        
        var successful = results.Count(r => r.Success);
        var failed = results.Count(r => !r.Success);
        var avgResponseTime = results.Where(r => r.Success).Any() 
            ? results.Where(r => r.Success).Average(r => r.ResponseTimeMs) 
            : 0;

        Console.WriteLine($"Всего тестов: {results.Count}");
        Console.WriteLine($"✓ Успешно: {successful} ({(double)successful / results.Count * 100:F1}%)");
        Console.WriteLine($"✗ Ошибок: {failed} ({(double)failed / results.Count * 100:F1}%)");
        
        if (successful > 0)
        {
            Console.WriteLine($"Среднее время отклика: {avgResponseTime:F0}ms");
        }
        
        Console.WriteLine($"{'=',-60}\n");
    }
}
