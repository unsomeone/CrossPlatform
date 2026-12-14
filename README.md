# CrossApp

Наскрізний проєкт з крос-платформного програмування.

## Предметна область

**Склад**. Сутності: `Product` (товар), `StockBatch` (партія), `Warehouse` (склад), `Movement` (переміщення).

Призначення: облік залишків товарів по партіях.

## Структура проєкту

- `src/Core/EnvironmentInfo.cs` — збір параметрів середовища виконання (`EnvironmentSnapshot`).
- `src/Core/Dto/` — незмінні record-типи даних (`ProductDto`, `WarehouseDto`, `ImportResult<T>`).
- `src/Core/Import/` — імпортери даних (`ProductCsvImporter`, `ProductJsonImporter`).
- `src/Cli/Program.cs` — консольна точка входу, вибір імпортера за розширенням та форматування результату.
- `data/` — зразки вхідних даних (`sample.csv`, `sample.json`).

## Формат файлів імпорту

- **CSV (`data/sample.csv`)**: кодування **UTF-8**, роздільник — крапка з комою (`;`), перший рядок — заголовок `id;sku;name;unit;quantity` (пропускається), рядки з `#` або порожні ігноруються. Числа парсяться з `CultureInfo.InvariantCulture`.
- **JSON (`data/sample.json`)**: масив об'єктів `ProductDto` у кодуванні UTF-8 (регістр імен властивостей не враховується).

## Запуск

```bash
dotnet build
dotnet run --project src/Cli
dotnet run --project src/Cli -- data/sample.json
dotnet run --project src/Cli -- data/missing.csv
```

## Середовище

- .NET SDK 9.0.309 (цільовий TFM: `net8.0` LTS)
- Windows 11 x64 (`win-x64`)
