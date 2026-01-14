using ClosedXML.Excel;
using ConnectionsTester.Models;

namespace ConnectionsTester.Services;

public class ExcelWriter
{
    public void WriteResults(List<TestResult> results, string filePath)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Результаты тестирования");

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
            var cell = worksheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        for (int i = 0; i < results.Count; i++)
        {
            var result = results[i];
            var row = i + 2;

            worksheet.Cell(row, 1).Value = result.Connection.IpAddress ?? "";
            worksheet.Cell(row, 2).Value = result.Connection.Port;
            worksheet.Cell(row, 3).Value = result.Connection.HostName ?? "";
            worksheet.Cell(row, 4).Value = result.Connection.Description ?? "";
            worksheet.Cell(row, 5).Value = result.Success ? "Успешно" : "Ошибка";
            worksheet.Cell(row, 6).Value = result.Success ? result.ResponseTimeMs : "";
            worksheet.Cell(row, 7).Value = result.ErrorMessage ?? "";
            worksheet.Cell(row, 8).Value = result.TestTime.ToString("yyyy-MM-dd HH:mm:ss");

            var statusCell = worksheet.Cell(row, 5);
            statusCell.Style.Fill.BackgroundColor = result.Success 
                ? XLColor.LightGreen 
                : XLColor.LightCoral;
            
            for (int col = 1; col <= headers.Length; col++)
            {
                worksheet.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
        }

        worksheet.Columns().AdjustToContents();

        workbook.SaveAs(filePath);

        Console.WriteLine($"\n✓ Результаты сохранены в файл: {filePath}");
    }

    public void CreateSampleFile(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Соединения");

        worksheet.Cell(1, 1).Value = "IP Адрес";
        worksheet.Cell(1, 2).Value = "Порт";
        worksheet.Cell(1, 3).Value = "Имя хоста";
        worksheet.Cell(1, 4).Value = "Описание";

        for (int i = 1; i <= 4; i++)
        {
            var cell = worksheet.Cell(1, i);
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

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
            
            worksheet.Cell(row, 1).Value = data.Ip;
            worksheet.Cell(row, 2).Value = data.Port;
            worksheet.Cell(row, 3).Value = data.Host;
            worksheet.Cell(row, 4).Value = data.Desc;

            for (int col = 1; col <= 4; col++)
            {
                worksheet.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
        }

        worksheet.Columns().AdjustToContents();

        workbook.SaveAs(filePath);

        Console.WriteLine($"✓ Создан пример файла: {filePath}");
    }
}
