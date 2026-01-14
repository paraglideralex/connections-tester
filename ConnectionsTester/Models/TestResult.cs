namespace ConnectionsTester.Models;

/// <summary>
/// Результат тестирования соединения
/// </summary>
public class TestResult
{
    /// <summary>
    /// Информация о соединении
    /// </summary>
    public ConnectionInfo Connection { get; set; } = null!;
    
    /// <summary>
    /// Успешно ли соединение
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Время отклика в миллисекундах
    /// </summary>
    public long ResponseTimeMs { get; set; }
    
    /// <summary>
    /// Сообщение об ошибке (если есть)
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Время проведения теста
    /// </summary>
    public DateTime TestTime { get; set; } = DateTime.Now;

    public override string ToString()
    {
        var status = Success ? "✓ Успешно" : "✗ Ошибка";
        var time = Success ? $"{ResponseTimeMs}ms" : "";
        var error = !Success && !string.IsNullOrEmpty(ErrorMessage) ? $" ({ErrorMessage})" : "";
        return $"[{TestTime:HH:mm:ss}] {Connection} - {status} {time}{error}";
    }
}
