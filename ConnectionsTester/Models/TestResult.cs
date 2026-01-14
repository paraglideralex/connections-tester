namespace ConnectionsTester.Models;

public class TestResult
{
    public ConnectionInfo Connection { get; set; } = null!;
    public bool Success { get; set; }
    public long ResponseTimeMs { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime TestTime { get; set; } = DateTime.Now;

    public override string ToString()
    {
        var status = Success ? "✓ Успешно" : "✗ Ошибка";
        var time = Success ? $"{ResponseTimeMs}ms" : "";
        var error = !Success && !string.IsNullOrEmpty(ErrorMessage) ? $" ({ErrorMessage})" : "";
        return $"[{TestTime:HH:mm:ss}] {Connection} - {status} {time}{error}";
    }
}
