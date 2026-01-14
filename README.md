# ConnectionsTester

Консольное приложение для мониторинга сетевых соединений. Тестирует доступность хостов и портов из Excel файла и сохраняет результаты.

## Быстрый старт

1. Создайте пример файла:
```powershell
cd ConnectionsTester
dotnet run create-sample
```

2. Настройте `appsettings.json`:
```json
{
  "ConnectionTester": {
    "InputFile": "Data/conn-test-sample.xlsx",
    "OutputFile": "",
    "Parallel": true,
    "TestHostNames": true,
    "TimeoutSeconds": 5
  }
}
```

3. Запустите:
```powershell
dotnet run
```

## Настройки

Все настройки в `appsettings.json`:

- `InputFile` - путь к входному Excel файлу (рекомендуется в папке `Data/`)
- `OutputFile` - путь к выходному файлу (пусто = автогенерация с датой)
- `Parallel` - параллельное выполнение (true/false)
- `TestHostNames` - тестировать DNS имена (true/false)
- `TimeoutSeconds` - таймаут в секундах

## Файлы

- **Входные файлы**: `Data/` - папка автоматически копируется при сборке
- **Выходные файлы**: сохраняются в текущую директорию
- **Настройки**: `appsettings.json` (Production) и `appsettings.Development.json` (для отладки)

## Формат Excel

| IP Адрес | Порт | Имя хоста | Описание |
|----------|------|-----------|----------|
| 8.8.8.8 | 443 | dns.google | Google DNS |
| | 443 | github.com | GitHub |

## Отладка

В Visual Studio/Rider выберите профиль "ConnectionsTester" (Development) и нажмите F5. Настройки возьмутся из `appsettings.Development.json`.
