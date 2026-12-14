# CrossApp

Наскрізний проєкт з крос-платформного програмування.

## Предметна область

**Склад**. Сутності: `Product` (товар), `StockBatch` (партія), `Warehouse` (склад), `Movement` (переміщення).

Призначення: облік залишків товарів по партіях.

## Запуск

```bash
dotnet build
dotnet run --project src/Cli
```

Режим виводу у форматі JSON (один рядок):

```bash
dotnet run --project src/Cli -- --json
```

## Середовище

- .NET SDK 9.0.309 (цільовий TFM: `net8.0` LTS)
- Windows 11 x64 (`win-x64`)
