using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Utils.Helpers;

namespace Application.Common.Extensions;

public static class SettingExtensions
{
    public static Task<List<Setting>> GetByGroupAsync(
        this DbSet<Setting> dbSet,
        string group = "General",
        CancellationToken ct = default)
        => dbSet.AsNoTracking()
            .Where(s => s.Group == group)
            .ToListAsync(ct);

    public static async Task<T> GetByGroupAsync<T>(
        this DbSet<Setting> dbSet,
        string group = "General",
        CancellationToken ct = default) where T : new()
    {
        var settings = await dbSet.GetByGroupAsync(group, ct);
        if (settings.Count == 0)
            return new T();

        var dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        foreach (var setting in settings)
        {
            dict[setting.Key] = ConvertByDataType(setting.Value, setting.DataType);
        }

        var json = JsonSerializer.Serialize(dict);
        return JsonSerializer.Deserialize<T>(json) ?? new T();
    }

    public static Task<Setting> GetByKeyAsync(
        this DbSet<Setting> dbSet,
        string key,
        string group = "General",
        CancellationToken ct = default)
        => dbSet.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Key == key && s.Group == group, ct);

    public static async Task<string> GetValueAsync(
        this DbSet<Setting> dbSet,
        string key,
        string group = "General",
        CancellationToken ct = default)
    {
        var setting = await dbSet.GetByKeyAsync(key, group, ct);
        return setting?.Value;
    }

    public static async Task<T> GetValueAsync<T>(
        this DbSet<Setting> dbSet,
        string key,
        string group = "General",
        CancellationToken ct = default)
    {
        var value = await dbSet.GetValueAsync(key, group, ct);
        return value.ConvertTo<T>();
    }

    public static async Task<T> GetValueOrDefaultAsync<T>(
        this DbSet<Setting> dbSet,
        string key,
        string group = "General",
        T defaultValue = default,
        CancellationToken ct = default)
    {
        var value = await dbSet.GetValueAsync(key, group, ct);
        if (string.IsNullOrWhiteSpace(value))
            return defaultValue;

        try
        {
            return value.ConvertTo<T>();
        }
        catch
        {
            return defaultValue;
        }
    }

    public static async Task UpdateValueAsync(
        this DbSet<Setting> dbSet,
        string key,
        string newValue,
        string group = "General",
        CancellationToken ct = default)
    {
        var setting = await dbSet.FirstOrDefaultAsync(s => s.Key == key && s.Group == group, ct);
        if (setting != null)
        {
            setting.Value = newValue;
            dbSet.Update(setting);
        }
    }

    private static object ConvertByDataType(string value, Core.Enums.ESettingDataType dataType)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return dataType.ToString().ToLowerInvariant() switch
        {
            "int" or "int32" => int.TryParse(value, out var i) ? i : value,
            "long" or "int64" => long.TryParse(value, out var l) ? l : value,
            "bool" or "boolean" => bool.TryParse(value, out var b) ? b : value,
            "decimal" => decimal.TryParse(value, out var dec) ? dec : value,
            "double" => double.TryParse(value, out var dbl) ? dbl : value,
            _ => value
        };
    }
}
