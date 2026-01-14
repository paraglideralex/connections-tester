using OfficeOpenXml;
using OfficeOpenXml.Style;
using ConnectionsTester.Models;
using System.Drawing;

namespace ConnectionsTester.Services;

/// <summary>
/// Сервис для записи результатов тестирования в Excel файл
/// </summary>
public class ExcelWriter
{
    public ExcelWriter()
    {
        // Установка контекста лицензии для EPPlus
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    /// <summary>
    /// Сохраняет результаты тестирования в Excel файл
    /// </summary>
    /// <param name="results">Результаты тестирования</param>
    /// <param name="filePath">Путь к выходному файлу</param>
    public void WriteResults(List<TestResult> results, string filePath)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Результаты тестирования");

        // Заголовки
        var headers = new[] 
        { 
            "IP Адрес", 
            "Порт", 
            "Имя хоста", 
            "Описание", 
            "Статус", 
            "Время отклика (ms)", 
            "Сообщение об ошибке", 
            "Время теста" 
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cells[1, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
        }

        // Данные
        for (int i = 0; i < results.Count; i++)
        {
            var result = results[i];
            var row = i + 2;

            worksheet.Cells[row, 1].Value = result.Connection.IpAddress ?? "";
            worksheet.Cells[row, 2].Value = result.Connection.Port;
            worksheet.Cells[row, 3].Value = result.Connection.HostName ?? "";
            worksheet.Cells[row, 4].Value = result.Connection.Description ?? "";
            worksheet.Cells[row, 5].Value = result.Success ? "Успешно" : "Ошибка";
            worksheet.Cells[row, 6].Value = result.Success ? result.ResponseTimeMs : (object)"";
            worksheet.Cells[row, 7].Value = result.ErrorMessage ?? "";
            worksheet.Cells[row, 8].Value = result.TestTime.ToString("yyyy-MM-dd HH:mm:ss");

            // Цветовая индикация статуса
            var statusCell = worksheet.Cells[row, 5];
            statusCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            statusCell.Style.Fill.BackgroundColor.SetColor(
                result.Success ? Color.LightGreen : Color.LightCoral);
            
            // Обводка для всех ячеек строки
            for (int col = 1; col <= headers.Length; col++)
            {
                worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }
        }

        // Автоподбор ширины столбцов
        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

        // Сохранение файла
        var fileInfo = new FileInfo(filePath);
        package.SaveAs(fileInfo);

        Console.WriteLine($"\n✓ Результаты сохранены в файл: {filePath}");
    }

    /// <summary>
    /// Создает пример Excel файла с тестовыми данными
    /// </summary>
    public void CreateSampleFile(string filePath)
    {
        // Создаем директорию Data если её нет
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Соединения");

        // Заголовки
        worksheet.Cells[1, 1].Value = "IP Адрес";
        worksheet.Cells[1, 2].Value = "Порт";
        worksheet.Cells[1, 3].Value = "Имя хоста";
        worksheet.Cells[1, 4].Value = "Описание";

        // Форматирование заголовков
        for (int i = 1; i <= 4; i++)
        {
            var cell = worksheet.Cells[1, i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
        }

        // Примеры данных
        var sampleData = new[]
        {
            new { Ip = "8.8.8.8", Port = 53, Host = "dns.google", Desc = "Google DNS" },
            new { Ip = "1.1.1.1", Port = 443, Host = "one.one.one.one", Desc = "Cloudflare DNS" },
            new { Ip = "", Port = 443, Host = "github.com", Desc = "GitHub" },
            new { Ip = "", Port = 80, Host = "example.com", Desc = "Example Domain" },
        };

        for (int i = 0; i < sampleData.Length; i++)
        {
            var data = sampleData[i];
            var row = i + 2;
            
            worksheet.Cells[row, 1].Value = data.Ip;
            worksheet.Cells[row, 2].Value = data.Port;
            worksheet.Cells[row, 3].Value = data.Host;
            worksheet.Cells[row, 4].Value = data.Desc;

            for (int col = 1; col <= 4; col++)
            {
                worksheet.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

        var fileInfo = new FileInfo(filePath);
        package.SaveAs(fileInfo);

        Console.WriteLine($"✓ Создан пример файла: {filePath}");
    }
}
