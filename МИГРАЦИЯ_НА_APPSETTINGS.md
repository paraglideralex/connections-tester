# Миграция на appsettings.json

## Что изменилось?

В версии 1.1.0 параметры командной строки **заменены** на конфигурационные файлы `appsettings.json`. Это сделано для упрощения отладки и разработки.

## Преимущества новой версии

✅ **Удобная отладка** - просто нажмите F5 в IDE  
✅ **Не нужно запоминать параметры** - все в файле  
✅ **Быстрое переключение** между конфигурациями  
✅ **Поддержка разных сред** - Production, Development  
✅ **Фиксированные настройки** для воспроизводимых результатов  

## Таблица миграции

### Старый способ (CLI) → Новый способ (appsettings.json)

| Было (v1.0) | Стало (v1.1) |
|-------------|--------------|
| `dotnet run -- -i input.xlsx` | `"InputFile": "input.xlsx"` в appsettings.json |
| `dotnet run -- -o output.xlsx` | `"OutputFile": "output.xlsx"` в appsettings.json |
| `dotnet run -- -p false` | `"Parallel": false` в appsettings.json |
| `dotnet run -- -th false` | `"TestHostNames": false` в appsettings.json |
| `dotnet run -- -t 10` | `"TimeoutSeconds": 10` в appsettings.json |
| `dotnet run -- create-sample` | `dotnet run create-sample` (без изменений) |

## Примеры миграции

### Пример 1: Простой запуск

**Было:**
```powershell
dotnet run -- -i connections.xlsx
```

**Стало:**

**appsettings.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "connections.xlsx",
    "OutputFile": "",
    "Parallel": true,
    "TestHostNames": true,
    "TimeoutSeconds": 5
  }
}
```

**Запуск:**
```powershell
dotnet run
```

---

### Пример 2: Последовательное выполнение с таймаутом

**Было:**
```powershell
dotnet run -- -i test.xlsx -p false -t 15
```

**Стало:**

**appsettings.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "test.xlsx",
    "OutputFile": "",
    "Parallel": false,
    "TestHostNames": true,
    "TimeoutSeconds": 15
  }
}
```

**Запуск:**
```powershell
dotnet run
```

---

### Пример 3: Только IP адреса

**Было:**
```powershell
dotnet run -- -i ips.xlsx -th false
```

**Стало:**

**appsettings.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "ips.xlsx",
    "OutputFile": "",
    "Parallel": true,
    "TestHostNames": false,
    "TimeoutSeconds": 5
  }
}
```

**Запуск:**
```powershell
dotnet run
```

---

### Пример 4: Все параметры

**Было:**
```powershell
dotnet run -- -i input.xlsx -o results.xlsx -p false -th true -t 20
```

**Стало:**

**appsettings.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "input.xlsx",
    "OutputFile": "results.xlsx",
    "Parallel": false,
    "TestHostNames": true,
    "TimeoutSeconds": 20
  }
}
```

**Запуск:**
```powershell
dotnet run
```

## Работа с несколькими конфигурациями

### Раньше

Нужно было запоминать и вводить разные команды:

```powershell
# Быстрая проверка
dotnet run -- -i quick.xlsx -t 3

# Тщательная проверка
dotnet run -- -i thorough.xlsx -p false -t 30

# Локальная сеть
dotnet run -- -i local.xlsx -th false
```

### Теперь

Создайте разные конфигурационные файлы:

**appsettings.Quick.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "quick.xlsx",
    "OutputFile": "quick-results.xlsx",
    "Parallel": true,
    "TestHostNames": true,
    "TimeoutSeconds": 3
  }
}
```

**appsettings.Thorough.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "thorough.xlsx",
    "OutputFile": "thorough-results.xlsx",
    "Parallel": false,
    "TestHostNames": true,
    "TimeoutSeconds": 30
  }
}
```

**appsettings.Local.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "local.xlsx",
    "OutputFile": "local-results.xlsx",
    "Parallel": true,
    "TestHostNames": false,
    "TimeoutSeconds": 5
  }
}
```

**Запуск:**
```powershell
# Быстрая проверка
$env:DOTNET_ENVIRONMENT = "Quick"
dotnet run

# Тщательная проверка
$env:DOTNET_ENVIRONMENT = "Thorough"
dotnet run

# Локальная сеть
$env:DOTNET_ENVIRONMENT = "Local"
dotnet run
```

## Отладка

### Раньше (v1.0)

Отладка была сложной - нужно было настраивать аргументы командной строки в IDE:

```json
// launch.json (старый)
{
  "args": ["-i", "test.xlsx", "-p", "false", "-t", "10"]
}
```

### Теперь (v1.1)

Просто используйте `appsettings.Development.json`:

```json
{
  "ConnectionTester": {
    "InputFile": "test.xlsx",
    "OutputFile": "debug-results.xlsx",
    "Parallel": false,
    "TestHostNames": true,
    "TimeoutSeconds": 10
  }
}
```

И запускайте отладку (F5) - все настройки применятся автоматически!

## Скрипты автоматизации

### Раньше

```powershell
# check-daily.ps1
dotnet run --project ConnectionsTester -- -i daily-check.xlsx -o "results-$(Get-Date -Format 'yyyyMMdd').xlsx" -t 10
```

### Теперь

**appsettings.Daily.json:**
```json
{
  "ConnectionTester": {
    "InputFile": "daily-check.xlsx",
    "OutputFile": "",  // автоматическая генерация имени с датой
    "Parallel": true,
    "TestHostNames": true,
    "TimeoutSeconds": 10
  }
}
```

**check-daily.ps1:**
```powershell
$env:DOTNET_ENVIRONMENT = "Daily"
dotnet run --project ConnectionsTester
```

Или еще проще - просто скопируйте `appsettings.Daily.json` в `appsettings.json`:

```powershell
# check-daily.ps1
Copy-Item appsettings.Daily.json appsettings.json -Force
dotnet run --project ConnectionsTester
```

## Планировщик задач (Task Scheduler)

### Раньше

```powershell
$action = New-ScheduledTaskAction -Execute "dotnet" `
    -Argument "run --project C:\path\to\ConnectionsTester -- -i connections.xlsx -t 15"
```

### Теперь

Настройте `appsettings.json` один раз:

```powershell
$action = New-ScheduledTaskAction -Execute "dotnet" `
    -Argument "run --project C:\path\to\ConnectionsTester" `
    -WorkingDirectory "C:\path\to\ConnectionsTester\ConnectionsTester"
```

## Часто задаваемые вопросы

### Q: Можно ли вернуться к CLI параметрам?

A: Нет, CLI параметры удалены из проекта. Но вы можете создать обертку на PowerShell, которая будет менять `appsettings.json` перед запуском.

### Q: Как быстро менять один параметр?

A: Используйте разные конфигурационные файлы или отредактируйте `appsettings.json` перед запуском.

### Q: Что если мне нужно много разных конфигураций?

A: Создайте отдельный файл для каждой конфигурации (`appsettings.Config1.json`, `appsettings.Config2.json` и т.д.) и переключайтесь через переменную окружения `DOTNET_ENVIRONMENT`.

### Q: Работают ли старые скрипты?

A: Нет, нужно обновить скрипты согласно этому руководству.

## Обертка для обратной совместимости

Если вам критически важна обратная совместимость, создайте PowerShell обертку:

**run-with-args.ps1:**
```powershell
param(
    [string]$InputFile = "conn-test.xlsx",
    [string]$OutputFile = "",
    [bool]$Parallel = $true,
    [bool]$TestHostNames = $true,
    [int]$TimeoutSeconds = 5
)

# Создаем временный конфиг
$config = @{
    ConnectionTester = @{
        InputFile = $InputFile
        OutputFile = $OutputFile
        Parallel = $Parallel
        TestHostNames = $TestHostNames
        TimeoutSeconds = $TimeoutSeconds
    }
} | ConvertTo-Json -Depth 3

# Сохраняем
$config | Out-File -FilePath "ConnectionsTester\appsettings.json" -Encoding UTF8

# Запускаем
dotnet run --project ConnectionsTester
```

**Использование:**
```powershell
.\run-with-args.ps1 -InputFile "test.xlsx" -Parallel $false -TimeoutSeconds 15
```

## Резюме

Переход на `appsettings.json` делает разработку удобнее:

✅ **Проще отлаживать** - не нужно настраивать аргументы  
✅ **Меньше ошибок** - все параметры в одном месте  
✅ **Быстрее работать** - просто `dotnet run`  
✅ **Легче поддерживать** - понятные JSON файлы  

Для большинства случаев миграция занимает 5 минут:
1. Создайте `appsettings.json` с вашими параметрами
2. Замените `dotnet run -- -i ... -o ...` на `dotnet run`
3. Готово!
