# ردگیری تاریخ‌ها با Interceptor

در بسیاری از پروژه‌ها، توسعه‌دهندگان مجبورند در هر Command Handler به صورت دستی مقادیر `CreatedDate` و `LastUpdateDate` را تنظیم کنند. این کار هم تکراری است و هم مستعد فراموشی. در **AuroraBase**، این مسئولیت به صورت متمرکز به **`AuditableEntityInterceptor`** در لایه `Infrastructure` سپرده شده است.

---

## EF Core Interceptor چگونه کار می‌کند؟

`SaveChangesInterceptor` به چرخه حیات `DbContext` متصل می‌شود و دقیقاً پیش از ارسال دستورات `INSERT` و `UPDATE` به دیتابیس (`SavingChangesAsync`)، لیست موجودیت‌های تغییریافته در `ChangeTracker` را بررسی می‌کند.

---

## پیاده‌سازی `AuditableEntityInterceptor`

```csharp
public sealed class AuditableEntityInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void UpdateAuditFields(DbContext? context)
    {
        if (context is null) return;

        var now = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = now;
                entry.Entity.LastUpdateDate = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.LastUpdateDate = now;
            }
        }
    }
}
```

---

## چرا این روش برتر از تنظیم دستی در Handler است؟

- **اصل تک‌مسئولیتی (SRP)**: Handlerها فقط روی منطق تجاری تمرکز دارند.
- **یکپارچگی زمانی**: تمام رکوردها در یک تراکنش از زمان استاندارد `DateTime.UtcNow` استفاده می‌کنند.
- **عدم امکان فراموشی**: هر موجودیتی که `IAuditableEntity` را پیاده‌سازی کند، به صورت خودکار ردگیری می‌شود.

> ⚠️ **هشدار**: دستورات بالک جدید EF Core مانند `ExecuteUpdateAsync` از Change Tracker عبور نمی‌کنند؛ بنابراین در صورت استفاده از `ExecuteUpdateAsync`، فیلد `LastUpdateDate` را در خود کوئری مقداردهی کنید.
