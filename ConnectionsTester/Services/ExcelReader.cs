using ClosedXML.Excel;
using ConnectionsTester.Models;

namespace ConnectionsTester.Services;

public class ExcelReader
{
    public List<ConnectionInfo> ReadConnections(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл не найден: {filePath}");
        }

        var connections = new List<ConnectionInfo>();

        using var workbook = new XLWorkbook(filePath);
        var worksheet = workbook.Worksheets.FirstOrDefault();

        if (worksheet == null)
        {
            throw new InvalidOperationException("Excel файл не содержит листов");
        }

        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
        
        for (int row = 2; row <= lastRow; row++)
        {
            var ipAddress = worksheet.Cell(row, 1).Value.ToString()?.Trim();
            var portValue = worksheet.Cell(row, 2).Value.ToString()?.Trim();
            var hostName = worksheet.Cell(row, 3).Value.ToString()?.Trim();
            var description = worksheet.Cell(row, 4).Value.ToString()?.Trim();

            if (string.IsNullOrEmpty(ipAddress) && string.IsNullOrEmpty(hostName))
            {
                continue;
            }

            if (!int.TryParse(portValue, out var port))
            {
                Console.WriteLine($"⚠ Строка {row}: некорректный порт '{portValue}', пропускаем");
                continue;
            }

            connections.Add(new ConnectionInfo
            {
                IpAddress = string.IsNullOrEmpty(ipAddress) ? null : ipAddress,
                Port = port,
                HostName = string.IsNullOrEmpty(hostName) ? null : hostName,
                Description = description
            });
        }

        return connections;
    }
}
