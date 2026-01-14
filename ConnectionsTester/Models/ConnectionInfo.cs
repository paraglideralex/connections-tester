namespace ConnectionsTester.Models;

public class ConnectionInfo
{
    public string? IpAddress { get; set; }
    public int Port { get; set; }
    public string? HostName { get; set; }
    public string? Description { get; set; }

    public override string ToString()
    {
        var address = !string.IsNullOrEmpty(HostName) ? HostName : IpAddress;
        return $"{address}:{Port}";
    }
}
