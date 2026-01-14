namespace ConnectionsTester.Models;

/// <summary>
/// Информация о соединении для тестирования
/// </summary>
public class ConnectionInfo
{
    /// <summary>
    /// IP адрес
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// Порт
    /// </summary>
    public int Port { get; set; }
    
    /// <summary>
    /// Строковый адрес (DNS имя, например github.com)
    /// </summary>
    public string? HostName { get; set; }
    
    /// <summary>
    /// Описание соединения (опционально)
    /// </summary>
    public string? Description { get; set; }

    public override string ToString()
    {
        var address = !string.IsNullOrEmpty(HostName) ? HostName : IpAddress;
        return $"{address}:{Port}";
    }
}
