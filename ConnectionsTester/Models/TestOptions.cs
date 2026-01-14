namespace ConnectionsTester.Models;

/// <summary>
/// Опции для тестирования соединений
/// </summary>
public class TestOptions
{
    /// <summary>
    /// Путь к входному Excel файлу
    /// </summary>
    public string InputFile { get; set; } = "conn-test.xlsx";
    
    /// <summary>
    /// Путь к выходному Excel файлу с результатами
    /// </summary>
    public string OutputFile { get; set; } = "conn-test-results.xlsx";
    
    /// <summary>
    /// Использовать параллельное выполнение
    /// </summary>
    public bool Parallel { get; set; } = true;
    
    /// <summary>
    /// Тестировать также по строковым адресам (DNS именам)
    /// </summary>
    public bool TestHostNames { get; set; } = true;
    
    /// <summary>
    /// Таймаут для каждого соединения в секундах
    /// </summary>
    public int TimeoutSeconds { get; set; } = 5;
}
