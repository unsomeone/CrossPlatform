# CrossApp

Наскрізний проєкт з крос-платформного програмування.

## Предметна область

**Склад**. Сутності: `Product` (товар), `StockBatch` (партія), `Warehouse` (склад), `Movement` (переміщення).

Призначення: облік залишків товарів по партіях.

## Структура проєкту

- `src/Core` — бібліотека класів (`classlib`, `net8.0`), містить логіку збору інформації про середовище (`EnvironmentInfo`, `EnvironmentSnapshot`) без залежності від консолі.
- `src/Cli` — консольний застосунок (`console`, `net8.0`), посилається на `Core` (`ProjectReference`) і відповідає лише за форматування виводу.

## Запуск

```bash
dotnet build
dotnet run --project src/Cli
```

Режим виводу у форматі JSON (один рядок):

```bash
dotnet run --project src/Cli -- --json
```

## Порівняння режимів публікації (`win-x64`, `net8.0`)

| Режим публікації | Команда | Кількість файлів | Розмір | Потрібен .NET Runtime на цільовій ОС | Прив'язка до RID |
| --- | --- | ---: | ---: | --- | --- |
| Framework-dependent (FDD) | `dotnet publish src/Cli -c Release -r win-x64 --self-contained false` | 7 | 0.19 МБ | Так (`.NET 8`) | Слабка |
| Self-contained (SCD) | `dotnet publish src/Cli -c Release -r win-x64 --self-contained true` | 189 | 70.72 МБ | Ні | Обов'язкова |
| Single-file (SCD) | `dotnet publish src/Cli -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true` | 3 | 64.42 МБ | Ні | Обов'язкова |

## Середовище

- .NET SDK 9.0.309 (цільовий TFM: `net8.0` LTS)
- Windows 11 x64 (`win-x64`)
