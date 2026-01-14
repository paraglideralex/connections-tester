using OfficeOpenXml;
using ConnectionsTester.Models;

namespace ConnectionsTester.Services;

/// <summary>
/// Сервис для чтения данных о соединениях из Excel файла
/// </summary>
public class ExcelReader
{
    public ExcelReader()
    {
        // Установка контекста лицензии для EPPlus
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    /// <summary>
    /// Читает информацию о соединениях из Excel файла
    /// </summary>
    /// <param name="filePath">Путь к Excel файлу</param>
    /// <returns>Список соединений для тестирования</returns>
    public List<ConnectionInfo> ReadConnections(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл не найден: {filePath}");
        }

        var connections = new List<ConnectionInfo>();

        using var package = new ExcelPackage(new FileInfo(filePath));
        var worksheet = package.Workbook.Worksheets.FirstOrDefault();

        if (worksheet == null)
        {
            throw new InvalidOperationException("Excel файл не содержит листов");
        }

        var rowCount = worksheet.Dimension?.Rows ?? 0;
        
        // Начинаем со второй строки (первая - заголовки)
        for (int row = 2; row <= rowCount; row++)
        {
            var ipAddress = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
            var portValue = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
            var hostName = worksheet.Cells[row, 3].Value?.ToString()?.Trim();
            var description = worksheet.Cells[row, 4].Value?.ToString()?.Trim();

            // Пропускаем пустые строки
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
