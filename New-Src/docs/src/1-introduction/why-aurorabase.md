# چرا AuroraBase؟

بسیاری از قالب‌های .NET همچنان از الگوهای قدیمی **Generic Repository** و **Unit of Work** روی **Entity Framework Core** استفاده می‌کنند. در **AuroraBase**، پس از بازنگری کامل معماری، این لایه‌های انتزاعی اضافه حذف شده و جای خود را به **CQRS خالص با `IApplicationDbContext`** داده‌اند.

---

## چرا Generic Repository روی EF Core یک Anti-Pattern است؟

خودِ `DbContext` در EF Core در واقع یک **Unit of Work** و هر `DbSet<T>` یک **Repository** کامل است. پیچیدن آن‌ها در یک لایه جدید مشکلات جدی ایجاد می‌کند:

1. **دوگانگی و انتزاع نشتی (Leaky Abstraction & Double Abstraction)**:
   - اگر Repository متد `IQueryable<T> GetAll()` را برگرداند، تمام منطق EF Core به بیرون نشت کرده و هدف انتزاع از بین می‌رود.
   - اگر متدهایی مثل `Find(Expression<Func<T, bool>>)` بنویسید، مجبور می‌شوید ده‌ها متد تکراری برای `Include`، `OrderBy`، `AsNoTracking` و صفحه‌بندی بسازید.
2. **از دست رفتن قابلیت‌های مدرن EF Core 8/9+**:
   - دسترسی مستقیم به `ExecuteUpdateAsync`، `ExecuteDeleteAsync`، `ProjectToType<TDto>` و کوئری‌های بهینه SQL در پشت اینترفیس‌های جنریک محدود یا غیرممکن می‌شود.
3. **سربار حافظه و CPU**:
   - در بسیاری از Repositoryها، موجودیت کامل (Full Entity) از دیتابیس خوانده می‌شود و سپس در حافظه به DTO تبدیل می‌گردد؛ در حالی که با Projection مستقیم در SQL، فقط ستون‌های مورد نیاز واکشی می‌شوند.

> ⚠️ **هشدار**: استفاده از `GenericRepository<T>` روی EF Core معمولاً منجر به کوئری‌های N+1، بارگذاری ستون‌های اضافه و پیچیدگی بی‌دلیل در تست‌ها و نگهداری کد می‌شود.

---

## راه‌حل AuroraBase: الگوی CQRS خالص

در **AuroraBase**، مسیر خواندن (**Read**) و نوشتن (**Write**) به صورت شفاف از هم جدا شده‌اند:

- **Read Side**: استفاده مستقیم از `IApplicationDbContext` با `.AsNoTracking()` و `.ProjectToType<TDto>()` (Mapster) برای تولید سریع‌ترین کوئری SQL ممکن.
- **Write Side**: استفاده از Change Tracker بومی EF Core، Interceptorها و تراکنش‌های ناهمگام (`BeginTransactionAsync`) برای عملیات اتمیک.

```mermaid
flowchart LR
    C[Controller] --> M[MediatR]
    M --> B[Pipeline Behaviors<br/>Validation / Caching / Logging]
    B --> Q[Query Handler<br/>AsNoTracking + ProjectToType]
    B --> CMD[Command Handler<br/>Entity Mutation + SaveChangesAsync]
    Q --> DB[(IApplicationDbContext)]
    CMD --> DB
```

---

## مقایسه: Generic Repository در برابر CQRS در AuroraBase

| معیار | Generic Repository + UoW | AuroraBase (Pure CQRS + `IApplicationDbContext`) |
| :--- | :--- | :--- |
| **تعداد لایه‌های انتزاعی** | دو لایه (`Repository` روی `DbSet`) | یک لایه (`IApplicationDbContext`) |
| **کارایی Read** | واکشی کامل Entity و مپینگ در حافظه | Projection مستقیم در SQL (`AsNoTracking` + `ProjectToType`) |
| **قابلیت‌های EF Core 8/9** | محدودشده به متدهای اینترفیس | دسترسی کامل (`ExecuteUpdateAsync`، `ExecuteDeleteAsync`، ...) |
| **کدهای تکراری (Boilerplate)** | بالا (CRUDهای تکراری برای هر Entity) | نزدیک به صفر |
| **خوانایی و نگهداری** | پراکنده در Repositoryهای مختلف | متمرکز در Feature/Handler مربوطه |

> 💡 **نکته**: با این معماری، سیستم‌های مبتنی بر **AuroraBase** در سناریوهای خواندن و گزارش‌گیری معمولاً **۲ تا ۳ برابر سریع‌تر** عمل کرده و حجم کد زیرساختی به شکل چشمگیری کاهش می‌یابد.
