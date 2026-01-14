using Microsoft.Extensions.Configuration;
using ConnectionsTester.Models;
using ConnectionsTester.Services;

namespace ConnectionsTester;

class Program
{
    static async Task<int> Main(string[] args)
    {
        // Загружаем конфигурацию из appsettings.json
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production"}.json", optional: true, reloadOnChange: true)
            .Build();

        // Проверяем команду create-sample
        if (args.Length > 0 && args[0] == "create-sample")
        {
            var fileName = args.Length > 1 ? args[1] : "Data/conn-test-sample.xlsx";
            CreateSampleFile(fileName);
            return 0;
        }

        // Читаем настройки из конфигурации
        var options = new TestOptions();
        configuration.GetSection("ConnectionTester").Bind(options);

        // Если OutputFile пустой, генерируем имя с датой
        if (string.IsNullOrEmpty(options.OutputFile))
        {
            options.OutputFile = $"conn-test-results-{DateTime.Now:yyyyMMdd-HHmmss}.xlsx";
        }

        await RunTests(options);
        return 0;
    }

    static async Task RunTests(TestOptions options)
    {
        try
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║        ConnectionsTester - Тестирование соединений         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            // Выводим текущие настройки
            Console.WriteLine("📋 Настройки:");
            Console.WriteLine($"   Входной файл: {options.InputFile}");
            Console.WriteLine($"   Выходной файл: {options.OutputFile}");
            Console.WriteLine($"   Режим: {(options.Parallel ? "Параллельный" : "Последовательный")}");
            Console.WriteLine($"   Тестировать DNS имена: {(options.TestHostNames ? "Да" : "Нет")}");
            Console.WriteLine($"   Таймаут: {options.TimeoutSeconds} сек\n");

            // Чтение соединений из Excel
            Console.WriteLine($"📖 Чтение файла: {options.InputFile}");
            var reader = new ExcelReader();
            var connections = reader.ReadConnections(options.InputFile);

            if (connections.Count == 0)
            {
                Console.WriteLine("⚠ В файле не найдено соединений для тестирования");
                return;
            }

            Console.WriteLine($"✓ Загружено соединений: {connections.Count}\n");

            // Тестирование соединений
            var tester = new ConnectionTester(options.TimeoutSeconds);
            var results = await tester.TestConnectionsAsync(connections, options);

            // Сохранение результатов
            var writer = new ExcelWriter();
            writer.WriteResults(results, options.OutputFile);

            Console.WriteLine("\n✅ Тестирование завершено успешно!");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
            Console.WriteLine($"\nПодсказка:");
            Console.WriteLine($"  1. Создайте пример файла: dotnet run create-sample");
            Console.WriteLine($"  2. Или укажите правильный путь в appsettings.json\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Произошла ошибка: {ex.Message}");
            Console.WriteLine($"\nДетали:\n{ex}");
        }
    }

    static void CreateSampleFile(string file)
    {
        try
        {
            Console.WriteLine("📝 Создание примера файла...\n");
            var writer = new ExcelWriter();
            writer.CreateSampleFile(file);
            Console.WriteLine($"\n✅ Пример файла создан: {file}");
            Console.WriteLine("\nТеперь вы можете:");
            Console.WriteLine($"  1. Отредактировать файл {file}");
            Console.WriteLine($"  2. Указать путь в appsettings.json: \"InputFile\": \"{file}\"");
            Console.WriteLine($"  3. Запустить: dotnet run\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка при создании файла: {ex.Message}");
        }
    }
}
