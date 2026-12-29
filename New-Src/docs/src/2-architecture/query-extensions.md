# الگوی Query Extensions

در **AuroraBase**، به جای ساختن کلاس‌های Repository برای نگهداری کوئری‌های پرکاربرد، از **Extension Methods روی `IQueryable<T>` و `DbSet<T>`** استفاده می‌کنیم. این الگو همان قابلیت استفاده مجدد را بدون هیچ سربار انتزاعی فراهم می‌کند.

---

## چرا Query Extensions بهتر از Repository است؟

- **بدون Wrapper اضافه**: مستقیماً روی `IQueryable<T>` یا `DbSet<T>` کار می‌کنند.
- **ترکیب‌پذیری کامل (Composability)**: می‌توانید چندین Extension را به هم زنجیر (Chain) کنید و در نهایت `ProjectToType` یا `ToListAsync` بزنید.
- **تمیز ماندن Handlerها**: شرط‌های تکراری و منطق واکشی در یک مکان متمرکز می‌شوند.

---

## مطالعه موردی واقعی: `SettingExtensions.cs`

فایل `Application/Common/Extensions/SettingExtensions.cs` نمونه‌ای واقعی از این الگو در **AuroraBase** است که روی `DbSet<Setting>` عملیات خواندن و تبدیل نوع (Typed Deserialization) را انجام می‌دهد:

### ۱. دریافت یک گروه تنظیمات به صورت Strongly-Typed (`GetByGroupAsync<T>`)

این متد تمام تنظیمات یک گروه را با `AsNoTracking()` می‌خواند، بر اساس `DataType` تبدیل می‌کند و در قالب یک کلاس تنظیمات (`T`) برمی‌گرداند:

```csharp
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
```

### ۲. دریافت مقدار با مقدار پیش‌فرض ایمن (`GetValueOrDefaultAsync<T>`)

```csharp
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
```

### نحوه استفاده در Handler

```csharp
var otpSettings = await context.Settings.GetByGroupAsync<OtpSettings>("Auth", ct);
var maxRetries = await context.Settings.GetValueOrDefaultAsync("MaxLoginRetries", "Security", 5, ct);
```

> 💡 **نکته**: با این روش، هیچ نیازی به `ISettingRepository` نیست و تمام متدها مستقیماً روی `context.Settings` در دسترس هستند.
