using System.Text;
using System.Text.Json;
using Core.Dto;

namespace Core.Import;

public static class ProductJsonImporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static ImportResult<ProductDto> Load(string path)
    {
        string json = File.ReadAllText(path, Encoding.UTF8);
        List<ProductDto> raw = JsonSerializer.Deserialize<List<ProductDto>>(json, Options) ?? [];

        var items = new List<ProductDto>();
        var errors = new List<string>();

        for (int i = 0; i < raw.Count; i++)
        {
            int index = i + 1;
            ProductDto dto = raw[i];

            string? error = dto switch
            {
                { Sku: "" } or { Name: "" } => "SKU або назва порожні",
                { Quantity: < 0 } => $"кількість '{dto.Quantity}' не є невід'ємним числом",
                _ when string.IsNullOrWhiteSpace(dto.Sku) || string.IsNullOrWhiteSpace(dto.Name) => "SKU або назва порожні",
                _ => null
            };

            if (error is not null)
                errors.Add($"запис {index}: {error}");
            else
                items.Add(dto);
        }

        return new ImportResult<ProductDto>(items, errors);
    }
}
